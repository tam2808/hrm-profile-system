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
public class HrEmployeesController : ControllerBase
{
    private readonly IHrEmployeeService _service;
    private readonly IExcelService _excelService;

    public HrEmployeesController(IHrEmployeeService service, IExcelService excelService)
    {
        _service = service;
        _excelService = excelService;
    }

    private int CurrentUserId
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 1;

    [HttpGet]
    public async Task<ActionResult<PagedResult<HrEmployeeDto>>> GetAll([FromQuery] HrEmployeeQueryDto query)
        => Ok(await _service.GetPagedAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HrEmployeeDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<HrEmployeeDto>> Create([FromBody] SaveHrEmployeeDto dto)
    {
        var created = await _service.CreateAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id = created.EmployeeID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<HrEmployeeDto>> Update(int id, [FromBody] SaveHrEmployeeDto dto)
        => Ok(await _service.UpdateAsync(id, dto, CurrentUserId));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteAsync(id, CurrentUserId);
        return NoContent();
    }

    /// <summary>Xuất danh sách nhân viên ra file Excel (áp dụng cùng bộ lọc của trang).</summary>
    [HttpGet("export")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Export([FromQuery] HrEmployeeQueryDto query)
    {
        var bytes = await _excelService.ExportEmployeesAsync(query);
        var fileName = $"DanhSachNhanVien_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>Import danh sách nhân viên từ file Excel (.xlsx).</summary>
    [HttpPost("import")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<EmployeeImportResultDto>> Import(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ValidationException("ERR_IMPORT_FILE_REQUIRED", "Vui lòng chọn file Excel để import.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext != ".xlsx")
            throw new ValidationException("ERR_IMPORT_FILE_FORMAT", "Chỉ hỗ trợ file .xlsx.");

        await using var stream = file.OpenReadStream();
        var result = await _excelService.ImportEmployeesAsync(stream, CurrentUserId);
        return Ok(result);
    }
}
