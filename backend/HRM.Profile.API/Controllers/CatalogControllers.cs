using HRM.Profile.API.Common;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Profile.API.Controllers;

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class CatalogUnitGroupController : ControllerBase
{
    private readonly ICatalogService _service;
    public CatalogUnitGroupController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CatalogUnitGroupDto>>> GetAll([FromQuery] PagedQueryDto query)
        => Ok(await _service.GetUnitGroupsAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogUnitGroupDto>> GetById(int id)
        => Ok(await _service.GetUnitGroupByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogUnitGroupDto>> Create([FromBody] SaveCatalogUnitGroupDto dto)
    {
        var created = await _service.CreateUnitGroupAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.CugID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogUnitGroupDto>> Update(int id, [FromBody] SaveCatalogUnitGroupDto dto)
        => Ok(await _service.UpdateUnitGroupAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteUnitGroupAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class CatalogUnitController : ControllerBase
{
    private readonly ICatalogService _service;
    public CatalogUnitController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CatalogUnitDto>>> GetAll([FromQuery] PagedQueryDto query, [FromQuery] int? cugId)
        => Ok(await _service.GetUnitsAsync(query, cugId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogUnitDto>> GetById(int id)
        => Ok(await _service.GetUnitByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogUnitDto>> Create([FromBody] SaveCatalogUnitDto dto)
    {
        var created = await _service.CreateUnitAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.UnitID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogUnitDto>> Update(int id, [FromBody] SaveCatalogUnitDto dto)
        => Ok(await _service.UpdateUnitAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteUnitAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class CatalogDegreeController : ControllerBase
{
    private readonly ICatalogService _service;
    public CatalogDegreeController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CatalogDegreeDto>>> GetAll([FromQuery] PagedQueryDto query)
        => Ok(await _service.GetDegreesAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogDegreeDto>> GetById(int id)
        => Ok(await _service.GetDegreeByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogDegreeDto>> Create([FromBody] SaveCatalogDegreeDto dto)
    {
        var created = await _service.CreateDegreeAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.HocViID }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogDegreeDto>> Update(int id, [FromBody] SaveCatalogDegreeDto dto)
        => Ok(await _service.UpdateDegreeAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteDegreeAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class CatalogPositionController : ControllerBase
{
    private readonly ICatalogService _service;
    public CatalogPositionController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CatalogPositionDto>>> GetAll([FromQuery] PagedQueryDto query)
        => Ok(await _service.GetPositionsAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogPositionDto>> GetById(int id)
        => Ok(await _service.GetPositionByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogPositionDto>> Create([FromBody] SaveCatalogPositionDto dto)
    {
        var created = await _service.CreatePositionAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.ChucVuId }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CatalogPositionDto>> Update(int id, [FromBody] SaveCatalogPositionDto dto)
        => Ok(await _service.UpdatePositionAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeletePositionAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class HrTrainingClassificationController : ControllerBase
{
    private readonly ICatalogService _service;
    public HrTrainingClassificationController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CodeNameCatalogDto>>> GetAll([FromQuery] PagedQueryDto query)
        => Ok(await _service.GetTrainingClassificationsAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CodeNameCatalogDto>> GetById(int id)
        => Ok(await _service.GetTrainingClassificationByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Create([FromBody] SaveCodeNameCatalogDto dto)
    {
        var created = await _service.CreateTrainingClassificationAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Update(int id, [FromBody] SaveCodeNameCatalogDto dto)
        => Ok(await _service.UpdateTrainingClassificationAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteTrainingClassificationAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class HrSalaryRankController : ControllerBase
{
    private readonly ICatalogService _service;
    public HrSalaryRankController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CodeNameCatalogDto>>> GetAll([FromQuery] PagedQueryDto query)
        => Ok(await _service.GetSalaryRanksAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CodeNameCatalogDto>> GetById(int id)
        => Ok(await _service.GetSalaryRankByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Create([FromBody] SaveCodeNameCatalogDto dto)
    {
        var created = await _service.CreateSalaryRankAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Update(int id, [FromBody] SaveCodeNameCatalogDto dto)
        => Ok(await _service.UpdateSalaryRankAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteSalaryRankAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class HrSalaryGroupController : ControllerBase
{
    private readonly ICatalogService _service;
    public HrSalaryGroupController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CodeNameCatalogDto>>> GetAll([FromQuery] PagedQueryDto query)
        => Ok(await _service.GetSalaryGroupsAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CodeNameCatalogDto>> GetById(int id)
        => Ok(await _service.GetSalaryGroupByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Create([FromBody] SaveCodeNameCatalogDto dto)
    {
        var created = await _service.CreateSalaryGroupAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Update(int id, [FromBody] SaveCodeNameCatalogDto dto)
        => Ok(await _service.UpdateSalaryGroupAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteSalaryGroupAsync(id);
        return NoContent();
    }
}

[ApiController]
[Route("api/v1/hrm/[controller]")]
[Authorize(Roles = "ADMIN,HR_MANAGER,EMPLOYEE")]
public class HrSalaryStepController : ControllerBase
{
    private readonly ICatalogService _service;
    public HrSalaryStepController(ICatalogService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<PagedResult<CodeNameCatalogDto>>> GetAll([FromQuery] PagedQueryDto query)
        => Ok(await _service.GetSalaryStepsAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CodeNameCatalogDto>> GetById(int id)
        => Ok(await _service.GetSalaryStepByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Create([FromBody] SaveCodeNameCatalogDto dto)
    {
        var created = await _service.CreateSalaryStepAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<ActionResult<CodeNameCatalogDto>> Update(int id, [FromBody] SaveCodeNameCatalogDto dto)
        => Ok(await _service.UpdateSalaryStepAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "ADMIN,HR_MANAGER")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.SoftDeleteSalaryStepAsync(id);
        return NoContent();
    }
}
