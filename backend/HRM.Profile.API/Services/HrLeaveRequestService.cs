using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;
using ValidationException = HRM.Profile.API.Common.ValidationException;

namespace HRM.Profile.API.Services;

public interface IHrLeaveRequestService
{
    Task<PagedResult<HrLeaveRequestDto>> GetPagedAsync(LeaveRequestQueryDto query);
    Task<HrLeaveRequestDto> GetByIdAsync(int id);
    Task<HrLeaveRequestDto> CreateAsync(SaveHrLeaveRequestDto dto, int currentUserId);
    Task<HrLeaveRequestDto> DecideAsync(int id, LeaveDecisionDto dto, int approverUserId);
    Task CancelAsync(int id, int currentUserId);
}

public class HrLeaveRequestService : IHrLeaveRequestService
{
    private readonly AppDbContext _context;

    public HrLeaveRequestService(AppDbContext context)
    {
        _context = context;
    }

    private static readonly Dictionary<int, string> LeaveTypeNames = new()
    {
        { 1, "Nghỉ phép năm" },
        { 2, "Nghỉ ốm" },
        { 3, "Nghỉ không lương" },
        { 4, "Nghỉ thai sản" }
    };

    private static readonly Dictionary<int, string> StatusNames = new()
    {
        { 0, "Chờ duyệt" },
        { 1, "Đã duyệt" },
        { 2, "Từ chối" },
        { 3, "Đã hủy" }
    };

    public async Task<PagedResult<HrLeaveRequestDto>> GetPagedAsync(LeaveRequestQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;

        var q = _context.HrLeaveRequests.AsNoTracking()
            .Include(r => r.Employee)
            .AsQueryable();

        if (query.EmployeeID.HasValue)
            q = q.Where(r => r.EmployeeID == query.EmployeeID.Value);

        if (query.Status.HasValue)
            q = q.Where(r => r.Status == query.Status.Value);

        if (query.LeaveType.HasValue)
            q = q.Where(r => r.LeaveType == query.LeaveType.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(r => r.LeaveID)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new
            {
                r.LeaveID,
                r.EmployeeID,
                EmployeeCode = r.Employee != null ? r.Employee.EmployeeCode : null,
                EmployeeFullName = r.Employee != null ? r.Employee.FullName : null,
                r.LeaveType,
                r.FromDate,
                r.ToDate,
                r.Reason,
                r.Status,
                r.ApproverID,
                ApproverName = _context.Users.Where(u => u.UserID == r.ApproverID)
                    .Select(u => u.FullName ?? u.Username).FirstOrDefault(),
                r.ApproverNote,
                r.ApprovedAt,
                r.CreatedAt
            })
            .ToListAsync();

        var dtos = items.Select(r => new HrLeaveRequestDto
        {
            LeaveID = r.LeaveID,
            EmployeeID = r.EmployeeID,
            EmployeeCode = r.EmployeeCode,
            EmployeeFullName = r.EmployeeFullName,
            LeaveType = r.LeaveType,
            LeaveTypeName = LeaveTypeNames.GetValueOrDefault(r.LeaveType, "Khác"),
            FromDate = r.FromDate,
            ToDate = r.ToDate,
            NumberOfDays = (r.ToDate.Date - r.FromDate.Date).Days + 1,
            Reason = r.Reason,
            Status = r.Status,
            StatusName = StatusNames.GetValueOrDefault(r.Status, "Không rõ"),
            ApproverID = r.ApproverID,
            ApproverName = r.ApproverName,
            ApproverNote = r.ApproverNote,
            ApprovedAt = r.ApprovedAt,
            CreatedAt = r.CreatedAt
        }).ToList();

        return new PagedResult<HrLeaveRequestDto>
        {
            Items = dtos,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<HrLeaveRequestDto> GetByIdAsync(int id)
    {
        return await GetDtoAsync(id);
    }

    private async Task<HrLeaveRequestDto> GetDtoAsync(int id)
    {
        var entity = await _context.HrLeaveRequests.AsNoTracking()
            .Include(r => r.Employee)
            .FirstOrDefaultAsync(r => r.LeaveID == id)
            ?? throw new NotFoundException("ERR_LEAVE_ID_NOT_FOUND", $"Không tìm thấy đơn nghỉ phép với ID = {id}.");

        return new HrLeaveRequestDto
        {
            LeaveID = entity.LeaveID,
            EmployeeID = entity.EmployeeID,
            EmployeeCode = entity.Employee?.EmployeeCode,
            EmployeeFullName = entity.Employee?.FullName,
            LeaveType = entity.LeaveType,
            LeaveTypeName = LeaveTypeNames.GetValueOrDefault(entity.LeaveType, "Khác"),
            FromDate = entity.FromDate,
            ToDate = entity.ToDate,
            NumberOfDays = (entity.ToDate - entity.FromDate).Days + 1,
            Reason = entity.Reason,
            Status = entity.Status,
            StatusName = StatusNames.GetValueOrDefault(entity.Status, "Không rõ"),
            ApproverID = entity.ApproverID,
            ApproverName = await _context.Users.Where(u => u.UserID == entity.ApproverID)
                .Select(u => u.FullName ?? u.Username).FirstOrDefaultAsync(),
            ApproverNote = entity.ApproverNote,
            ApprovedAt = entity.ApprovedAt,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<HrLeaveRequestDto> CreateAsync(SaveHrLeaveRequestDto dto, int currentUserId)
    {
        if (dto.ToDate.Date < dto.FromDate.Date)
            throw new ValidationException("ERR_LEAVE_DATE_INVALID", "Ngày kết thúc không thể trước ngày bắt đầu.");

        var employeeExists = await _context.HrEmployees.AnyAsync(e => e.EmployeeID == dto.EmployeeID);
        if (!employeeExists)
            throw new NotFoundException("ERR_EMPLOYEE_ID_NOT_FOUND", $"Không tìm thấy nhân viên với ID = {dto.EmployeeID}.");

        // Kiểm tra trùng khoảng ngày nghỉ đang chờ duyệt hoặc đã duyệt
        var overlapping = await _context.HrLeaveRequests.AnyAsync(r =>
            r.EmployeeID == dto.EmployeeID &&
            (r.Status == 0 || r.Status == 1) &&
            r.FromDate.Date <= dto.ToDate.Date &&
            r.ToDate.Date >= dto.FromDate.Date);
        if (overlapping)
            throw new ConflictException("Nhân viên này đã có đơn nghỉ phép trùng khoảng ngày (đang chờ duyệt hoặc đã duyệt).");

        var entity = new HrLeaveRequest
        {
            EmployeeID = dto.EmployeeID,
            LeaveType = dto.LeaveType,
            FromDate = dto.FromDate.Date,
            ToDate = dto.ToDate.Date,
            Reason = dto.Reason?.Trim(),
            Status = 0,
            CreatedBy = currentUserId,
            CreatedAt = DateTime.Now
        };

        _context.HrLeaveRequests.Add(entity);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(entity.LeaveID);
    }

    public async Task<HrLeaveRequestDto> DecideAsync(int id, LeaveDecisionDto dto, int approverUserId)
    {
        var entity = await _context.HrLeaveRequests.FirstOrDefaultAsync(r => r.LeaveID == id)
            ?? throw new NotFoundException("ERR_LEAVE_ID_NOT_FOUND", $"Không tìm thấy đơn nghỉ phép với ID = {id}.");

        if (entity.Status != 0)
            throw new ConflictException("Đơn nghỉ phép này đã được xử lý, không thể duyệt lại.");

        entity.Status = dto.Approve ? 1 : 2;
        entity.ApproverID = approverUserId;
        entity.ApproverNote = dto.Note?.Trim();
        entity.ApprovedAt = DateTime.Now;
        entity.UpdatedBy = approverUserId;
        entity.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return await GetByIdAsync(entity.LeaveID);
    }

    public async Task CancelAsync(int id, int currentUserId)
    {
        var entity = await _context.HrLeaveRequests.FirstOrDefaultAsync(r => r.LeaveID == id)
            ?? throw new NotFoundException("ERR_LEAVE_ID_NOT_FOUND", $"Không tìm thấy đơn nghỉ phép với ID = {id}.");

        if (entity.Status != 0)
            throw new ConflictException("Chỉ có thể hủy đơn đang ở trạng thái chờ duyệt.");

        entity.Status = 3;
        entity.UpdatedBy = currentUserId;
        entity.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
    }
}
