using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Profile.API.Services;

public interface IHrEmployeeEmploymentService
{
    Task<PagedResult<HrEmployeeEmploymentDto>> GetPagedAsync(PagedQueryDto query, int? employeeId);
    Task<HrEmployeeEmploymentDto> GetByIdAsync(int id);
    Task<HrEmployeeEmploymentDto> CreateAsync(SaveHrEmployeeEmploymentDto dto);
    Task<HrEmployeeEmploymentDto> UpdateAsync(int id, SaveHrEmployeeEmploymentDto dto);
    Task SoftDeleteAsync(int id);
}

public class HrEmployeeEmploymentService : IHrEmployeeEmploymentService
{
    private readonly AppDbContext _context;

    public HrEmployeeEmploymentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<HrEmployeeEmploymentDto>> GetPagedAsync(PagedQueryDto query, int? employeeId)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var q = _context.HrEmployeeEmployments.AsNoTracking()
            .Include(e => e.Employee)
            .Include(e => e.Position)
            .Include(e => e.ConcurrentPositions)
                .ThenInclude(cp => cp.Position)
            .AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(e => e.IsActived == true);

        if (employeeId.HasValue)
            q = q.Where(e => e.EmployeeID == employeeId.Value);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(e =>
                (e.Employee != null && (e.Employee.EmployeeCode.Contains(kw) || (e.Employee.FullName != null && e.Employee.FullName.Contains(kw)))) ||
                (e.Position != null && e.Position.Name.Contains(kw)));
        }

        var total = await q.CountAsync();
        var entities = await q.OrderByDescending(e => e.EmploymentID)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = entities.Select(MapToDto).ToList();

        return new PagedResult<HrEmployeeEmploymentDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<HrEmployeeEmploymentDto> GetByIdAsync(int id)
    {
        var entity = await _context.HrEmployeeEmployments.AsNoTracking()
            .Include(e => e.Employee)
            .Include(e => e.Position)
            .Include(e => e.ConcurrentPositions)
                .ThenInclude(cp => cp.Position)
            .FirstOrDefaultAsync(e => e.EmploymentID == id)
            ?? throw new NotFoundException("ERR_EMPLOYMENT_ID_NOT_FOUND", $"Không tìm thấy thông tin bổ nhiệm với ID = {id}.");

        return MapToDto(entity);
    }

    public async Task<HrEmployeeEmploymentDto> CreateAsync(SaveHrEmployeeEmploymentDto dto)
    {
        var concurrentIds = await ValidateEmploymentDtoAsync(dto);

        var entity = new HrEmployeeEmployment
        {
            EmployeeID = dto.EmployeeID,
            PositionID = dto.PositionID,
            IsActived = dto.IsActived
        };

        _context.HrEmployeeEmployments.Add(entity);
        await _context.SaveChangesAsync();

        if (concurrentIds.Count > 0)
        {
            var concurrentEntities = concurrentIds.Select(posId => new HrEmployeeEmploymentConcurrentPosition
            {
                EmploymentID = entity.EmploymentID,
                PositionID = posId
            });

            await _context.HrEmployeeEmploymentConcurrentPositions.AddRangeAsync(concurrentEntities);
            await _context.SaveChangesAsync();
        }

        return await GetByIdAsync(entity.EmploymentID);
    }

    public async Task<HrEmployeeEmploymentDto> UpdateAsync(int id, SaveHrEmployeeEmploymentDto dto)
    {
        var entity = await _context.HrEmployeeEmployments
            .Include(e => e.ConcurrentPositions)
            .FirstOrDefaultAsync(e => e.EmploymentID == id)
            ?? throw new NotFoundException("ERR_EMPLOYMENT_ID_NOT_FOUND", $"Không tìm thấy thông tin bổ nhiệm với ID = {id}.");

        var newConcurrentIds = await ValidateEmploymentDtoAsync(dto);

        entity.EmployeeID = dto.EmployeeID;
        entity.PositionID = dto.PositionID;
        entity.IsActived = dto.IsActived;

        // Xóa các chức vụ kiêm nhiệm cũ không còn trong danh sách mới (RemoveMultiple / RemoveRange)
        var toRemove = entity.ConcurrentPositions
            .Where(cp => !newConcurrentIds.Contains(cp.PositionID))
            .ToList();

        if (toRemove.Count > 0)
        {
            _context.HrEmployeeEmploymentConcurrentPositions.RemoveRange(toRemove);
        }

        // Thêm các chức vụ kiêm nhiệm mới chưa có (AddRange)
        var existingIds = entity.ConcurrentPositions.Select(cp => cp.PositionID).ToHashSet();
        var toAdd = newConcurrentIds
            .Where(posId => !existingIds.Contains(posId))
            .Select(posId => new HrEmployeeEmploymentConcurrentPosition
            {
                EmploymentID = entity.EmploymentID,
                PositionID = posId
            })
            .ToList();

        if (toAdd.Count > 0)
        {
            await _context.HrEmployeeEmploymentConcurrentPositions.AddRangeAsync(toAdd);
        }

        await _context.SaveChangesAsync();
        return await GetByIdAsync(entity.EmploymentID);
    }

    public async Task SoftDeleteAsync(int id)
    {
        var entity = await _context.HrEmployeeEmployments.FirstOrDefaultAsync(e => e.EmploymentID == id)
            ?? throw new NotFoundException("ERR_EMPLOYMENT_ID_NOT_FOUND", $"Không tìm thấy thông tin bổ nhiệm với ID = {id}.");

        entity.IsActived = false;
        await _context.SaveChangesAsync();
    }

    private async Task<List<int>> ValidateEmploymentDtoAsync(SaveHrEmployeeEmploymentDto dto)
    {
        if (!await _context.HrEmployees.AnyAsync(e => e.EmployeeID == dto.EmployeeID))
            throw new NotFoundException("ERR_EMPLOYEE_ID_NOT_FOUND", $"Không tìm thấy nhân viên với ID = {dto.EmployeeID}.");

        if (!await _context.CatChucVus.AnyAsync(p => p.ChucVuId == dto.PositionID))
            throw new NotFoundException("ERR_POSITION_ID_NOT_FOUND", $"Không tìm thấy chức vụ chính với ID = {dto.PositionID}.");

        var distinctConcurrentIds = (dto.ConcurrentPositionIDs ?? new List<int>())
            .Distinct()
            .ToList();

        if (distinctConcurrentIds.Contains(dto.PositionID))
            throw new ValidationException("ERR_EMPLOYMENT_CONCURRENT_INVALID", "Chức vụ kiêm nhiệm không được trùng với chức vụ chính.");

        if (distinctConcurrentIds.Count > 0)
        {
            var validCount = await _context.CatChucVus.CountAsync(p => distinctConcurrentIds.Contains(p.ChucVuId));
            if (validCount != distinctConcurrentIds.Count)
                throw new NotFoundException("ERR_POSITION_ID_NOT_FOUND", "Một hoặc nhiều chức vụ kiêm nhiệm không tồn tại.");
        }

        return distinctConcurrentIds;
    }

    private static HrEmployeeEmploymentDto MapToDto(HrEmployeeEmployment e)
    {
        return new HrEmployeeEmploymentDto
        {
            EmploymentID = e.EmploymentID,
            EmployeeID = e.EmployeeID,
            EmployeeCode = e.Employee?.EmployeeCode,
            EmployeeFullName = e.Employee?.FullName,
            PositionID = e.PositionID,
            PositionName = e.Position?.Name,
            IsActived = e.IsActived,
            ConcurrentPositionIDs = e.ConcurrentPositions.Select(cp => cp.PositionID).ToList(),
            ConcurrentPositions = e.ConcurrentPositions
                .Select(cp => new ConcurrentPositionItemDto
                {
                    PositionID = cp.PositionID,
                    PositionName = cp.Position?.Name ?? string.Empty
                })
                .ToList()
        };
    }
}
