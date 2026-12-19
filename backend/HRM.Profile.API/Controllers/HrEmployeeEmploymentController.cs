using HRM.Profile.API.Common;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Profile.API.Controllers;

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class HrEmployeeEmploymentController : ControllerBase
{
    private readonly IHrEmployeeEmploymentService _service;

    public HrEmployeeEmploymentController(IHrEmployeeEmploymentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<HrEmployeeEmploymentDto>>> GetAll(
        [FromQuery] PagedQueryDto query,
        [FromQuery] int? employeeId)
        => Ok(await _service.GetPagedAsync(query, employeeId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HrEmployeeEmploymentDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<HrEmployeeEmploymentDto>> Create([FromBody] SaveHrEmployeeEmploymentDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.EmploymentID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<HrEmployeeEmploymentDto>> Update(int id, [FromBody] SaveHrEmployeeEmploymentDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteAsync(id);
        return NoContent();
    }
}
