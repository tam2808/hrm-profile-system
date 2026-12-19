using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Profile.API.Services;

public interface IAuditLogService
{
    Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditLogQueryDto query);
}

public class AuditLogService : IAuditLogService
{
    private readonly AppDbContext _context;

    public AuditLogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditLogQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 20 : query.PageSize;

        var q = _context.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.TableName))
            q = q.Where(l => l.TableName == query.TableName);

        if (!string.IsNullOrWhiteSpace(query.Action))
            q = q.Where(l => l.Action == query.Action);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(l =>
                (l.Username != null && l.Username.Contains(kw)) ||
                (l.RecordID != null && l.RecordID.Contains(kw)));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(l => l.AuditID)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new AuditLogDto
            {
                AuditID = l.AuditID,
                UserID = l.UserID,
                Username = l.Username,
                TableName = l.TableName,
                RecordID = l.RecordID,
                Action = l.Action,
                ChangedColumns = l.ChangedColumns,
                OldValues = l.OldValues,
                NewValues = l.NewValues,
                Timestamp = l.Timestamp
            })
            .ToListAsync();

        return new PagedResult<AuditLogDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }
}
