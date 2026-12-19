using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Profile.API.Services;

public interface IHrEmployeeWorkHistoryService
{
    Task<PagedResult<HrEmployeeWorkHistoryDto>> GetPagedAsync(WorkHistoryQueryDto query);
    Task<HrEmployeeWorkHistoryDto> GetByIdAsync(int id);
    Task<HrEmployeeWorkHistoryDto> CreateAsync(SaveHrEmployeeWorkHistoryDto dto, int currentUserId);
    Task<HrEmployeeWorkHistoryDto> UpdateAsync(int id, SaveHrEmployeeWorkHistoryDto dto, int currentUserId);
    Task SoftDeleteAsync(int id, int currentUserId);
}

public class HrEmployeeWorkHistoryService : IHrEmployeeWorkHistoryService
{
    private readonly AppDbContext _context;

    public HrEmployeeWorkHistoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<HrEmployeeWorkHistoryDto>> GetPagedAsync(WorkHistoryQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var q = _context.HrEmployeeWorkHistories.AsNoTracking()
            .Include(w => w.Employee)
            .Include(w => w.Position)
            .AsQueryable();

        // Mặc định chỉ lấy bản ghi đang hoạt động (isActived = 1), bỏ qua bản ghi đã xóa mềm (isActived = 2)
        if (query.IncludeInactive != true)
            q = q.Where(w => w.IsActived == 1);

        if (query.EmployeeID.HasValue)
            q = q.Where(w => w.EmployeeID == query.EmployeeID.Value);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(w =>
                w.UnitName.Contains(kw) ||
                (w.Employee != null && (w.Employee.EmployeeCode.Contains(kw) || (w.Employee.FullName != null && w.Employee.FullName.Contains(kw)))));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(w => w.FromDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(w => new HrEmployeeWorkHistoryDto
            {
                WorkHistoryID = w.WorkHistoryID,
                EmployeeID = w.EmployeeID,
                EmployeeCode = w.Employee != null ? w.Employee.EmployeeCode : null,
                EmployeeFullName = w.Employee != null ? w.Employee.FullName : null,
                FromDate = w.FromDate,
                ToDate = w.ToDate,
                UnitName = w.UnitName,
                PositionID = w.PositionID,
                PositionName = w.Position != null ? w.Position.Name : null,
                DecisionFileName = w.DecisionFileName,
                DecisionFilePath = w.DecisionFilePath,
                IsActived = w.IsActived,
                CreatedBy = w.CreatedBy,
                CreatedAt = w.CreatedAt,
                UpdatedBy = w.UpdatedBy,
                UpdatedAt = w.UpdatedAt
            })
            .ToListAsync();

        return new PagedResult<HrEmployeeWorkHistoryDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<HrEmployeeWorkHistoryDto> GetByIdAsync(int id)
    {
        var w = await _context.HrEmployeeWorkHistories.AsNoTracking()
            .Include(x => x.Employee)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.WorkHistoryID == id)
            ?? throw new NotFoundException("ERR_WORK_HISTORY_ID_NOT_FOUND", $"Không tìm thấy quá trình công tác với ID = {id}.");

        return new HrEmployeeWorkHistoryDto
        {
            WorkHistoryID = w.WorkHistoryID,
            EmployeeID = w.EmployeeID,
            EmployeeCode = w.Employee?.EmployeeCode,
            EmployeeFullName = w.Employee?.FullName,
            FromDate = w.FromDate,
            ToDate = w.ToDate,
            UnitName = w.UnitName,
            PositionID = w.PositionID,
            PositionName = w.Position?.Name,
            DecisionFileName = w.DecisionFileName,
            DecisionFilePath = w.DecisionFilePath,
            IsActived = w.IsActived,
            CreatedBy = w.CreatedBy,
            CreatedAt = w.CreatedAt,
            UpdatedBy = w.UpdatedBy,
            UpdatedAt = w.UpdatedAt
        };
    }

    public async Task<HrEmployeeWorkHistoryDto> CreateAsync(SaveHrEmployeeWorkHistoryDto dto, int currentUserId)
    {
        await ValidateWorkHistoryDtoAsync(dto);

        var entity = new HrEmployeeWorkHistory
        {
            EmployeeID = dto.EmployeeID,
            FromDate = dto.FromDate,
            ToDate = dto.ToDate,
            UnitName = dto.UnitName.Trim(), // Nhập text tự do
            PositionID = dto.PositionID,
            DecisionFileName = dto.DecisionFileName?.Trim(),
            DecisionFilePath = dto.DecisionFilePath?.Trim(),
            IsActived = 1,
            CreatedBy = currentUserId,
            CreatedAt = DateTime.Now
        };

        _context.HrEmployeeWorkHistories.Add(entity);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(entity.WorkHistoryID);
    }

    public async Task<HrEmployeeWorkHistoryDto> UpdateAsync(int id, SaveHrEmployeeWorkHistoryDto dto, int currentUserId)
    {
        var entity = await _context.HrEmployeeWorkHistories.FirstOrDefaultAsync(x => x.WorkHistoryID == id && x.IsActived == 1)
            ?? throw new NotFoundException("ERR_WORK_HISTORY_ID_NOT_FOUND", $"Không tìm thấy quá trình công tác với ID = {id}.");

        await ValidateWorkHistoryDtoAsync(dto);

        entity.EmployeeID = dto.EmployeeID;
        entity.FromDate = dto.FromDate;
        entity.ToDate = dto.ToDate;
        entity.UnitName = dto.UnitName.Trim();
        entity.PositionID = dto.PositionID;
        entity.DecisionFileName = dto.DecisionFileName?.Trim();
        entity.DecisionFilePath = dto.DecisionFilePath?.Trim();
        entity.UpdatedBy = currentUserId;
        entity.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(entity.WorkHistoryID);
    }

    public async Task SoftDeleteAsync(int id, int currentUserId)
    {
        var entity = await _context.HrEmployeeWorkHistories.FirstOrDefaultAsync(x => x.WorkHistoryID == id && x.IsActived == 1)
            ?? throw new NotFoundException("ERR_WORK_HISTORY_ID_NOT_FOUND", $"Không tìm thấy quá trình công tác với ID = {id}.");

        // Xóa mềm đặt isActived = 2, cập nhật deletedBy và deletedAt
        entity.IsActived = 2;
        entity.DeletedBy = currentUserId;
        entity.DeletedAt = DateTime.Now;

        await _context.SaveChangesAsync();
    }

    private async Task ValidateWorkHistoryDtoAsync(SaveHrEmployeeWorkHistoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.UnitName) || dto.UnitName.Trim().Length > 256)
            throw new ValidationException("ERR_WORK_HISTORY_UNIT_INVALID", "Tên đơn vị công tác không được để trống và tối đa 256 ký tự.");

        if (dto.ToDate.HasValue && dto.ToDate.Value <= dto.FromDate)
            throw new ValidationException("ERR_WORK_HISTORY_DATE_INVALID", "Ngày kết thúc (toDate) phải lớn hơn ngày bắt đầu (fromDate).");

        if (!await _context.HrEmployees.AnyAsync(e => e.EmployeeID == dto.EmployeeID))
            throw new NotFoundException("ERR_EMPLOYEE_ID_NOT_FOUND", $"Không tìm thấy nhân viên với ID = {dto.EmployeeID}.");

        if (!await _context.CatChucVus.AnyAsync(p => p.ChucVuId == dto.PositionID))
            throw new NotFoundException("ERR_POSITION_ID_NOT_FOUND", $"Không tìm thấy chức vụ với ID = {dto.PositionID}.");
    }
}
