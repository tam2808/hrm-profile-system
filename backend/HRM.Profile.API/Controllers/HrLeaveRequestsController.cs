using System.Security.Claims;
using HRM.Profile.API.Common;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Profile.API.Controllers;

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class HrLeaveRequestsController : ControllerBase
{
    private readonly IHrLeaveRequestService _service;

    public HrLeaveRequestsController(IHrLeaveRequestService service)
    {
        _service = service;
    }

    private int CurrentUserId
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 1;

    [HttpGet]
    public async Task<ActionResult<PagedResult<HrLeaveRequestDto>>> GetAll([FromQuery] LeaveRequestQueryDto query)
        => Ok(await _service.GetPagedAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HrLeaveRequestDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<HrLeaveRequestDto>> Create([FromBody] SaveHrLeaveRequestDto dto)
    {
        var created = await _service.CreateAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id = created.LeaveID }, created);
    }

    /// <summary>Duyệt hoặc từ chối đơn nghỉ phép (chỉ ADMIN / HR_MANAGER).</summary>
    [HttpPut("{id:int}/decision")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<HrLeaveRequestDto>> Decide(int id, [FromBody] LeaveDecisionDto dto)
        => Ok(await _service.DecideAsync(id, dto, CurrentUserId));

    /// <summary>Hủy đơn đang chờ duyệt.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        await _service.CancelAsync(id, CurrentUserId);
        return NoContent();
    }
}
