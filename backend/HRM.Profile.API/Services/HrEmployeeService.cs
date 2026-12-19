using System.ComponentModel.DataAnnotations;
using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;
using ValidationException = HRM.Profile.API.Common.ValidationException;

namespace HRM.Profile.API.Services;

public interface IHrEmployeeService
{
    Task<PagedResult<HrEmployeeDto>> GetPagedAsync(HrEmployeeQueryDto query);
    Task<HrEmployeeDto> GetByIdAsync(int id);
    Task<HrEmployeeDto> CreateAsync(SaveHrEmployeeDto dto, int currentUserId);
    Task<HrEmployeeDto> UpdateAsync(int id, SaveHrEmployeeDto dto, int currentUserId);
    Task SoftDeleteAsync(int id, int currentUserId);
}

public class HrEmployeeService : IHrEmployeeService
{
    private readonly AppDbContext _context;
    private static readonly EmailAddressAttribute EmailValidator = new();

    public HrEmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<HrEmployeeDto>> GetPagedAsync(HrEmployeeQueryDto query)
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

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(e => e.EmployeeID)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new HrEmployeeDto
            {
                EmployeeID = e.EmployeeID,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                DateOfBirth = e.DateOfBirth,
                GenderID = e.GenderID,
                DegreeID = e.DegreeID,
                DegreeName = e.Degree != null ? e.Degree.Name : null,
                UnitID = e.UnitID,
                UnitName = e.Unit != null ? e.Unit.UnitName : null,
                PositionID = e.PositionID,
                PositionName = e.Position != null ? e.Position.Name : null,
                Phone = e.Phone,
                Email = e.Email,
                IsActived = e.IsActived,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            })
            .ToListAsync();

        return new PagedResult<HrEmployeeDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<HrEmployeeDto> GetByIdAsync(int id)
    {
        var e = await _context.HrEmployees.AsNoTracking()
            .Include(x => x.Degree)
            .Include(x => x.Unit)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.EmployeeID == id)
            ?? throw new NotFoundException("ERR_EMPLOYEE_ID_NOT_FOUND", $"Không tìm thấy nhân viên với ID = {id}.");

        return new HrEmployeeDto
        {
            EmployeeID = e.EmployeeID,
            EmployeeCode = e.EmployeeCode,
            FullName = e.FullName,
            DateOfBirth = e.DateOfBirth,
            GenderID = e.GenderID,
            DegreeID = e.DegreeID,
            DegreeName = e.Degree?.Name,
            UnitID = e.UnitID,
            UnitName = e.Unit?.UnitName,
            PositionID = e.PositionID,
            PositionName = e.Position?.Name,
            Phone = e.Phone,
            Email = e.Email,
            IsActived = e.IsActived,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt
        };
    }

    public async Task<HrEmployeeDto> CreateAsync(SaveHrEmployeeDto dto, int currentUserId)
    {
        await ValidateEmployeeDtoAsync(dto, null);

        var entity = new HrEmployee
        {
            EmployeeCode = dto.EmployeeCode.Trim(),
            FullName = dto.FullName.Trim(),
            DateOfBirth = dto.DateOfBirth?.Date,
            GenderID = dto.GenderID,
            DegreeID = dto.DegreeID,
            UnitID = dto.UnitID,
            PositionID = dto.PositionID,
            Phone = dto.Phone?.Trim(),
            Email = dto.Email?.Trim(),
            IsActived = dto.IsActived,
            CreatedBy = currentUserId,
            CreatedAt = DateTime.Now
        };

        _context.HrEmployees.Add(entity);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(entity.EmployeeID);
    }

    public async Task<HrEmployeeDto> UpdateAsync(int id, SaveHrEmployeeDto dto, int currentUserId)
    {
        var entity = await _context.HrEmployees.FirstOrDefaultAsync(x => x.EmployeeID == id)
            ?? throw new NotFoundException("ERR_EMPLOYEE_ID_NOT_FOUND", $"Không tìm thấy nhân viên với ID = {id}.");

        await ValidateEmployeeDtoAsync(dto, id);

        entity.EmployeeCode = dto.EmployeeCode.Trim();
        entity.FullName = dto.FullName.Trim();
        entity.DateOfBirth = dto.DateOfBirth?.Date;
        entity.GenderID = dto.GenderID;
        entity.DegreeID = dto.DegreeID;
        entity.UnitID = dto.UnitID;
        entity.PositionID = dto.PositionID;
        entity.Phone = dto.Phone?.Trim();
        entity.Email = dto.Email?.Trim();
        entity.IsActived = dto.IsActived;
        entity.UpdatedBy = currentUserId;
        entity.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(entity.EmployeeID);
    }

    public async Task SoftDeleteAsync(int id, int currentUserId)
    {
        var entity = await _context.HrEmployees.FirstOrDefaultAsync(x => x.EmployeeID == id)
            ?? throw new NotFoundException("ERR_EMPLOYEE_ID_NOT_FOUND", $"Không tìm thấy nhân viên với ID = {id}.");

        entity.IsActived = false;
        entity.UpdatedBy = currentUserId;
        entity.UpdatedAt = DateTime.Now;
        entity.DeletedAt = DateTime.Now;

        await _context.SaveChangesAsync();
    }

    private async Task ValidateEmployeeDtoAsync(SaveHrEmployeeDto dto, int? excludeEmployeeId)
    {
        if (string.IsNullOrWhiteSpace(dto.EmployeeCode) || dto.EmployeeCode.Trim().Length > 32)
            throw new ValidationException("ERR_EMPLOYEE_CODE_INVALID", "Mã nhân viên không được để trống và tối đa 32 ký tự.");

        if (string.IsNullOrWhiteSpace(dto.FullName) || dto.FullName.Trim().Length > 128)
            throw new ValidationException("ERR_EMPLOYEE_NAME_INVALID", "Họ tên nhân viên không được để trống và tối đa 128 ký tự.");

        if (!string.IsNullOrWhiteSpace(dto.Email))
        {
            var email = dto.Email.Trim();
            if (email.Length > 128 || !EmailValidator.IsValid(email))
                throw new ValidationException("ERR_EMPLOYEE_EMAIL_INVALID", "Email nhân viên không đúng định dạng hoặc vượt quá 128 ký tự.");
        }

        if (!string.IsNullOrWhiteSpace(dto.Phone) && dto.Phone.Trim().Length > 20)
            throw new ValidationException("ERR_EMPLOYEE_PHONE_INVALID", "Số điện thoại tối đa 20 ký tự.");

        var code = dto.EmployeeCode.Trim();
        var duplicateCode = await _context.HrEmployees.AnyAsync(e =>
            e.EmployeeCode == code && (!excludeEmployeeId.HasValue || e.EmployeeID != excludeEmployeeId.Value));
        if (duplicateCode)
            throw new ConflictException($"Mã nhân viên '{code}' đã tồn tại.");

        if (dto.DegreeID.HasValue && !await _context.CatHocVis.AnyAsync(d => d.HocViID == dto.DegreeID.Value))
            throw new NotFoundException("ERR_DEGREE_ID_NOT_FOUND", $"Không tìm thấy học vị với ID = {dto.DegreeID.Value}.");

        if (dto.UnitID.HasValue && !await _context.CatalogUnits.AnyAsync(u => u.UnitID == dto.UnitID.Value))
            throw new NotFoundException("ERR_UNIT_ID_NOT_FOUND", $"Không tìm thấy đơn vị với ID = {dto.UnitID.Value}.");

        if (dto.PositionID.HasValue && !await _context.CatChucVus.AnyAsync(p => p.ChucVuId == dto.PositionID.Value))
            throw new NotFoundException("ERR_POSITION_ID_NOT_FOUND", $"Không tìm thấy chức vụ với ID = {dto.PositionID.Value}.");
    }
}
