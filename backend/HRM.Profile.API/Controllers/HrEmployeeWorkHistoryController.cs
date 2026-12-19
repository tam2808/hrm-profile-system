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
public class HrEmployeeWorkHistoryController : ControllerBase
{
    private readonly IHrEmployeeWorkHistoryService _service;

    public HrEmployeeWorkHistoryController(IHrEmployeeWorkHistoryService service)
    {
        _service = service;
    }

    private int CurrentUserId
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 1;

    [HttpGet]
    public async Task<ActionResult<PagedResult<HrEmployeeWorkHistoryDto>>> GetAll([FromQuery] WorkHistoryQueryDto query)
        => Ok(await _service.GetPagedAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HrEmployeeWorkHistoryDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<HrEmployeeWorkHistoryDto>> Create([FromBody] SaveHrEmployeeWorkHistoryDto dto)
    {
        var created = await _service.CreateAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id = created.WorkHistoryID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<HrEmployeeWorkHistoryDto>> Update(int id, [FromBody] SaveHrEmployeeWorkHistoryDto dto)
        => Ok(await _service.UpdateAsync(id, dto, CurrentUserId));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteAsync(id, CurrentUserId);
        return NoContent();
    }
}
