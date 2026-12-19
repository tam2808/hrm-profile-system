using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Profile.API.Controllers;

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _service;

    public AuditLogsController(IAuditLogService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> GetAll([FromQuery] AuditLogQueryDto query)
        => Ok(await _service.GetPagedAsync(query));
}
