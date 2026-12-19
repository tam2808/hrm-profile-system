using ClosedXML.Excel;
using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Profile.API.Services;

public interface IExcelService
{
    Task<byte[]> ExportEmployeesAsync(HrEmployeeQueryDto query);
    Task<EmployeeImportResultDto> ImportEmployeesAsync(Stream excelStream, int currentUserId);
}

public class ExcelService : IExcelService
{
    private readonly AppDbContext _context;

    public ExcelService(AppDbContext context)
    {
        _context = context;
    }

    // ==================== EXPORT ====================
    public async Task<byte[]> ExportEmployeesAsync(HrEmployeeQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var q = _context.HrEmployees.AsNoTracking()
            .Include(e => e.Degree)
            .Include(e => e.Unit)
            .Include(e => e.Position)
            .AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(e => e.IsActived == true && e.DeletedAt == null);
        if (query.UnitID.HasValue)
            q = q.Where(e => e.UnitID == query.UnitID.Value);
        if (query.PositionID.HasValue)
            q = q.Where(e => e.PositionID == query.PositionID.Value);
        if (query.DegreeID.HasValue)
            q = q.Where(e => e.DegreeID == query.DegreeID.Value);
        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(e =>
                e.EmployeeCode.Contains(kw) ||
                (e.FullName != null && e.FullName.Contains(kw)) ||
                (e.Email != null && e.Email.Contains(kw)) ||
                (e.Phone != null && e.Phone.Contains(kw)));
        }

        // Export toàn bộ kết quả khớp bộ lọc (không giới hạn trang)
        var employees = await q.OrderBy(e => e.EmployeeID)
            .Select(e => new
            {
                e.EmployeeCode,
                e.FullName,
                e.DateOfBirth,
                Gender = e.GenderID == 1 ? "Nam" : e.GenderID == 2 ? "Nữ" : "",
                DegreeName = e.Degree != null ? e.Degree.Name : "",
                UnitName = e.Unit != null ? e.Unit.UnitName : "",
                PositionName = e.Position != null ? e.Position.Name : "",
                e.Phone,
                e.Email,
                IsActived = e.IsActived == true ? "Đang làm việc" : "Ngừng hoạt động"
            })
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("NhanVien");

        var headers = new[]
        {
            "Mã NV", "Họ và tên", "Ngày sinh", "Giới tính", "Học vị",
            "Đơn vị", "Chức vụ", "Số điện thoại", "Email", "Trạng thái"
        };

        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1D4ED8");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        var row = 2;
        foreach (var e in employees)
        {
            ws.Cell(row, 1).Value = e.EmployeeCode;
            ws.Cell(row, 2).Value = e.FullName ?? "";
            ws.Cell(row, 3).Value = e.DateOfBirth?.ToString("dd/MM/yyyy") ?? "";
            ws.Cell(row, 4).Value = e.Gender;
            ws.Cell(row, 5).Value = e.DegreeName;
            ws.Cell(row, 6).Value = e.UnitName;
            ws.Cell(row, 7).Value = e.PositionName;
            ws.Cell(row, 8).Value = e.Phone ?? "";
            ws.Cell(row, 9).Value = e.Email ?? "";
            ws.Cell(row, 10).Value = e.IsActived;
            row++;
        }

        ws.Columns().AdjustToContents();
        ws.SheetView.FreezeRows(1);

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return ms.ToArray();
    }

    // ==================== IMPORT ====================
    public async Task<EmployeeImportResultDto> ImportEmployeesAsync(Stream excelStream, int currentUserId)
    {
        var result = new EmployeeImportResultDto();

        List<CatHocVi> degrees;
        List<CatalogUnit> units;
        List<CatChucVu> positions;
        try
        {
            using var workbook = new XLWorkbook(excelStream);
            var ws = workbook.Worksheet(1);
            degrees = await _context.CatHocVis.ToListAsync();
            units = await _context.CatalogUnits.ToListAsync();
            positions = await _context.CatChucVus.ToListAsync();

            var rows = ws.RowsUsed().Skip(1); // bỏ dòng tiêu đề

            foreach (var xlRow in rows)
            {
                var rowNumber = xlRow.RowNumber();
                var code = xlRow.Cell(1).GetString().Trim();
                var fullName = xlRow.Cell(2).GetString().Trim();

                if (string.IsNullOrEmpty(code) && string.IsNullOrEmpty(fullName))
                    continue; // dòng trống

                if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(fullName))
                {
                    result.Errors.Add(new EmployeeImportRowErrorDto
                    {
                        Row = rowNumber,
                        EmployeeCode = code,
                        Message = "Mã NV và Họ tên là bắt buộc."
                    });
                    continue;
                }

                if (code.Length > 32 || fullName.Length > 128)
                {
                    result.Errors.Add(new EmployeeImportRowErrorDto
                    {
                        Row = rowNumber,
                        EmployeeCode = code,
                        Message = "Mã NV tối đa 32 ký tự, họ tên tối đa 128 ký tự."
                    });
                    continue;
                }

                if (await _context.HrEmployees.AnyAsync(e => e.EmployeeCode == code))
                {
                    result.Errors.Add(new EmployeeImportRowErrorDto
                    {
                        Row = rowNumber,
                        EmployeeCode = code,
                        Message = $"Mã nhân viên '{code}' đã tồn tại trong hệ thống."
                    });
                    continue;
                }

                // Tra cứu danh mục theo TÊN trong file Excel
                var genderText = xlRow.Cell(4).GetString().Trim().ToLowerInvariant();
                var degreeName = xlRow.Cell(5).GetString().Trim();
                var unitName = xlRow.Cell(6).GetString().Trim();
                var positionName = xlRow.Cell(7).GetString().Trim();
                var phone = xlRow.Cell(8).GetString().Trim();
                var email = xlRow.Cell(9).GetString().Trim();

                DateTime? dob = null;
                var dobText = xlRow.Cell(3).GetString().Trim();
                if (!string.IsNullOrEmpty(dobText) &&
                    DateTime.TryParseExact(dobText, new[] { "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy" },
                        null, System.Globalization.DateTimeStyles.None, out var parsed))
                {
                    dob = parsed.Date;
                }
                else if (!string.IsNullOrEmpty(dobText))
                {
                    result.Errors.Add(new EmployeeImportRowErrorDto
                    {
                        Row = rowNumber, EmployeeCode = code,
                        Message = $"Ngày sinh '{dobText}' không đúng định dạng dd/MM/yyyy."
                    });
                    continue;
                }

                int? degreeId = null;
                if (!string.IsNullOrEmpty(degreeName))
                {
                    degreeId = degrees.FirstOrDefault(d =>
                        d.Name != null && d.Name.Equals(degreeName, StringComparison.OrdinalIgnoreCase))?.HocViID;
                    if (degreeId == null)
                    {
                        result.Errors.Add(new EmployeeImportRowErrorDto
                        {
                            Row = rowNumber, EmployeeCode = code,
                            Message = $"Không tìm thấy học vị '{degreeName}'."
                        });
                        continue;
                    }
                }

                int? unitId = null;
                if (!string.IsNullOrEmpty(unitName))
                {
                    unitId = units.FirstOrDefault(u =>
                        u.UnitName != null && u.UnitName.Equals(unitName, StringComparison.OrdinalIgnoreCase))?.UnitID;
                    if (unitId == null)
                    {
                        result.Errors.Add(new EmployeeImportRowErrorDto
                        {
                            Row = rowNumber, EmployeeCode = code,
                            Message = $"Không tìm thấy đơn vị '{unitName}'."
                        });
                        continue;
                    }
                }

                int? positionId = null;
                if (!string.IsNullOrEmpty(positionName))
                {
                    positionId = positions.FirstOrDefault(p =>
                        p.Name != null && p.Name.Equals(positionName, StringComparison.OrdinalIgnoreCase))?.ChucVuId;
                    if (positionId == null)
                    {
                        result.Errors.Add(new EmployeeImportRowErrorDto
                        {
                            Row = rowNumber, EmployeeCode = code,
                            Message = $"Không tìm thấy chức vụ '{positionName}'."
                        });
                        continue;
                    }
                }

                _context.HrEmployees.Add(new HrEmployee
                {
                    EmployeeCode = code,
                    FullName = fullName,
                    DateOfBirth = dob,
                    GenderID = genderText switch
                    {
                        "nam" => 1,
                        "nữ" or "nu" => 2,
                        _ => null
                    },
                    DegreeID = degreeId,
                    UnitID = unitId,
                    PositionID = positionId,
                    Phone = string.IsNullOrEmpty(phone) ? null : phone,
                    Email = string.IsNullOrEmpty(email) ? null : email,
                    IsActived = true,
                    CreatedBy = currentUserId,
                    CreatedAt = DateTime.Now
                });

                result.SuccessCount++;
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception ex) when (ex is not AppException)
        {
            throw new ValidationException("ERR_IMPORT_FILE_INVALID",
                "File Excel không đọc được hoặc sai cấu trúc. Vui lòng dùng mẫu: Mã NV | Họ tên | Ngày sinh | Giới tính | Học vị | Đơn vị | Chức vụ | SĐT | Email.");
        }

        return result;
    }
}
