using HRM.Profile.API.Common;
using HRM.Profile.API.Data;
using HRM.Profile.API.DTOs;
using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Profile.API.Services;

public interface ICatalogService
{
    // 1. CatalogUnitGroup
    Task<PagedResult<CatalogUnitGroupDto>> GetUnitGroupsAsync(PagedQueryDto query);
    Task<CatalogUnitGroupDto> GetUnitGroupByIdAsync(int id);
    Task<CatalogUnitGroupDto> CreateUnitGroupAsync(SaveCatalogUnitGroupDto dto);
    Task<CatalogUnitGroupDto> UpdateUnitGroupAsync(int id, SaveCatalogUnitGroupDto dto);
    Task SoftDeleteUnitGroupAsync(int id);

    // 2. CatalogUnit
    Task<PagedResult<CatalogUnitDto>> GetUnitsAsync(PagedQueryDto query, int? cugId);
    Task<CatalogUnitDto> GetUnitByIdAsync(int id);
    Task<CatalogUnitDto> CreateUnitAsync(SaveCatalogUnitDto dto);
    Task<CatalogUnitDto> UpdateUnitAsync(int id, SaveCatalogUnitDto dto);
    Task SoftDeleteUnitAsync(int id);

    // 3. CatalogDegree ([CAT.HocVi])
    Task<PagedResult<CatalogDegreeDto>> GetDegreesAsync(PagedQueryDto query);
    Task<CatalogDegreeDto> GetDegreeByIdAsync(int id);
    Task<CatalogDegreeDto> CreateDegreeAsync(SaveCatalogDegreeDto dto);
    Task<CatalogDegreeDto> UpdateDegreeAsync(int id, SaveCatalogDegreeDto dto);
    Task DeleteDegreeAsync(int id);

    // 4. CatalogPosition ([CAT.ChucVu])
    Task<PagedResult<CatalogPositionDto>> GetPositionsAsync(PagedQueryDto query);
    Task<CatalogPositionDto> GetPositionByIdAsync(int id);
    Task<CatalogPositionDto> CreatePositionAsync(SaveCatalogPositionDto dto);
    Task<CatalogPositionDto> UpdatePositionAsync(int id, SaveCatalogPositionDto dto);
    Task DeletePositionAsync(int id);

    // 5. HrTrainingClassification
    Task<PagedResult<CodeNameCatalogDto>> GetTrainingClassificationsAsync(PagedQueryDto query);
    Task<CodeNameCatalogDto> GetTrainingClassificationByIdAsync(int id);
    Task<CodeNameCatalogDto> CreateTrainingClassificationAsync(SaveCodeNameCatalogDto dto);
    Task<CodeNameCatalogDto> UpdateTrainingClassificationAsync(int id, SaveCodeNameCatalogDto dto);
    Task SoftDeleteTrainingClassificationAsync(int id);

    // 6. HrSalaryRank
    Task<PagedResult<CodeNameCatalogDto>> GetSalaryRanksAsync(PagedQueryDto query);
    Task<CodeNameCatalogDto> GetSalaryRankByIdAsync(int id);
    Task<CodeNameCatalogDto> CreateSalaryRankAsync(SaveCodeNameCatalogDto dto);
    Task<CodeNameCatalogDto> UpdateSalaryRankAsync(int id, SaveCodeNameCatalogDto dto);
    Task SoftDeleteSalaryRankAsync(int id);

    // 7. HrSalaryGroup
    Task<PagedResult<CodeNameCatalogDto>> GetSalaryGroupsAsync(PagedQueryDto query);
    Task<CodeNameCatalogDto> GetSalaryGroupByIdAsync(int id);
    Task<CodeNameCatalogDto> CreateSalaryGroupAsync(SaveCodeNameCatalogDto dto);
    Task<CodeNameCatalogDto> UpdateSalaryGroupAsync(int id, SaveCodeNameCatalogDto dto);
    Task SoftDeleteSalaryGroupAsync(int id);

    // 8. HrSalaryStep
    Task<PagedResult<CodeNameCatalogDto>> GetSalaryStepsAsync(PagedQueryDto query);
    Task<CodeNameCatalogDto> GetSalaryStepByIdAsync(int id);
    Task<CodeNameCatalogDto> CreateSalaryStepAsync(SaveCodeNameCatalogDto dto);
    Task<CodeNameCatalogDto> UpdateSalaryStepAsync(int id, SaveCodeNameCatalogDto dto);
    Task SoftDeleteSalaryStepAsync(int id);
}

public class CatalogService : ICatalogService
{
    private readonly AppDbContext _context;

    public CatalogService(AppDbContext context)
    {
        _context = context;
    }

    private static (int page, int pageSize) NormalizePaging(PagedQueryDto query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;
        return (page, pageSize);
    }

    private static void ValidateRequiredText(string? value, int maxLength, string msgCode, string fieldLabel)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > maxLength)
        {
            throw new ValidationException(msgCode, $"{fieldLabel} không được để trống và tối đa {maxLength} ký tự.");
        }
    }

    private static void ValidateCodeAndName(SaveCodeNameCatalogDto dto, string codeMsgCode, string nameMsgCode)
    {
        ValidateRequiredText(dto.Code, 32, codeMsgCode, "Mã danh mục");
        ValidateRequiredText(dto.Name, 128, nameMsgCode, "Tên danh mục");
    }

    // ==================== 1. CatalogUnitGroup ====================
    public async Task<PagedResult<CatalogUnitGroupDto>> GetUnitGroupsAsync(PagedQueryDto query)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.CatalogUnitGroups.AsNoTracking().AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(x => x.CugActived);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.CugName.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.CugID)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CatalogUnitGroupDto { CugID = x.CugID, CugName = x.CugName, CugActived = x.CugActived })
            .ToListAsync();

        return new PagedResult<CatalogUnitGroupDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CatalogUnitGroupDto> GetUnitGroupByIdAsync(int id)
    {
        var entity = await _context.CatalogUnitGroups.AsNoTracking().FirstOrDefaultAsync(x => x.CugID == id)
            ?? throw new NotFoundException("ERR_UNIT_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm đơn vị với ID = {id}.");

        return new CatalogUnitGroupDto { CugID = entity.CugID, CugName = entity.CugName, CugActived = entity.CugActived };
    }

    public async Task<CatalogUnitGroupDto> CreateUnitGroupAsync(SaveCatalogUnitGroupDto dto)
    {
        ValidateRequiredText(dto.CugName, 100, "ERR_UNIT_GROUP_NAME_INVALID", "Tên nhóm đơn vị");
        var name = dto.CugName.Trim();

        if (await _context.CatalogUnitGroups.AnyAsync(x => x.CugName == name))
            throw new ConflictException($"Nhóm đơn vị '{name}' đã tồn tại.");

        var entity = new CatalogUnitGroup { CugName = name, CugActived = dto.CugActived };
        _context.CatalogUnitGroups.Add(entity);
        await _context.SaveChangesAsync();

        return new CatalogUnitGroupDto { CugID = entity.CugID, CugName = entity.CugName, CugActived = entity.CugActived };
    }

    public async Task<CatalogUnitGroupDto> UpdateUnitGroupAsync(int id, SaveCatalogUnitGroupDto dto)
    {
        ValidateRequiredText(dto.CugName, 100, "ERR_UNIT_GROUP_NAME_INVALID", "Tên nhóm đơn vị");
        var entity = await _context.CatalogUnitGroups.FirstOrDefaultAsync(x => x.CugID == id)
            ?? throw new NotFoundException("ERR_UNIT_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm đơn vị với ID = {id}.");

        var name = dto.CugName.Trim();
        if (await _context.CatalogUnitGroups.AnyAsync(x => x.CugName == name && x.CugID != id))
            throw new ConflictException($"Nhóm đơn vị '{name}' đã tồn tại.");

        entity.CugName = name;
        entity.CugActived = dto.CugActived;
        await _context.SaveChangesAsync();

        return new CatalogUnitGroupDto { CugID = entity.CugID, CugName = entity.CugName, CugActived = entity.CugActived };
    }

    public async Task SoftDeleteUnitGroupAsync(int id)
    {
        var entity = await _context.CatalogUnitGroups.FirstOrDefaultAsync(x => x.CugID == id)
            ?? throw new NotFoundException("ERR_UNIT_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm đơn vị với ID = {id}.");

        entity.CugActived = false;
        await _context.SaveChangesAsync();
    }

    // ==================== 2. CatalogUnit ====================
    public async Task<PagedResult<CatalogUnitDto>> GetUnitsAsync(PagedQueryDto query, int? cugId)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.CatalogUnits.AsNoTracking().Include(x => x.UnitGroup).AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(x => x.IsActived == true);

        if (cugId.HasValue)
            q = q.Where(x => x.CugID == cugId.Value);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.UnitName.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.UnitID)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CatalogUnitDto
            {
                UnitID = x.UnitID,
                UnitName = x.UnitName,
                CugID = x.CugID,
                CugName = x.UnitGroup != null ? x.UnitGroup.CugName : null,
                IsActived = x.IsActived
            })
            .ToListAsync();

        return new PagedResult<CatalogUnitDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CatalogUnitDto> GetUnitByIdAsync(int id)
    {
        var entity = await _context.CatalogUnits.AsNoTracking().Include(x => x.UnitGroup)
            .FirstOrDefaultAsync(x => x.UnitID == id)
            ?? throw new NotFoundException("ERR_UNIT_ID_NOT_FOUND", $"Không tìm thấy đơn vị với ID = {id}.");

        return new CatalogUnitDto
        {
            UnitID = entity.UnitID,
            UnitName = entity.UnitName,
            CugID = entity.CugID,
            CugName = entity.UnitGroup?.CugName,
            IsActived = entity.IsActived
        };
    }

    public async Task<CatalogUnitDto> CreateUnitAsync(SaveCatalogUnitDto dto)
    {
        ValidateRequiredText(dto.UnitName, 128, "ERR_UNIT_NAME_INVALID", "Tên đơn vị");

        if (!await _context.CatalogUnitGroups.AnyAsync(g => g.CugID == dto.CugID))
            throw new NotFoundException("ERR_UNIT_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm đơn vị với ID = {dto.CugID}.");

        var name = dto.UnitName.Trim();
        if (await _context.CatalogUnits.AnyAsync(x => x.UnitName == name && x.CugID == dto.CugID))
            throw new ConflictException($"Đơn vị '{name}' đã tồn tại trong nhóm đơn vị này.");

        var entity = new CatalogUnit { UnitName = name, CugID = dto.CugID, IsActived = dto.IsActived };
        _context.CatalogUnits.Add(entity);
        await _context.SaveChangesAsync();

        return await GetUnitByIdAsync(entity.UnitID);
    }

    public async Task<CatalogUnitDto> UpdateUnitAsync(int id, SaveCatalogUnitDto dto)
    {
        ValidateRequiredText(dto.UnitName, 128, "ERR_UNIT_NAME_INVALID", "Tên đơn vị");
        var entity = await _context.CatalogUnits.FirstOrDefaultAsync(x => x.UnitID == id)
            ?? throw new NotFoundException("ERR_UNIT_ID_NOT_FOUND", $"Không tìm thấy đơn vị với ID = {id}.");

        if (!await _context.CatalogUnitGroups.AnyAsync(g => g.CugID == dto.CugID))
            throw new NotFoundException("ERR_UNIT_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm đơn vị với ID = {dto.CugID}.");

        var name = dto.UnitName.Trim();
        if (await _context.CatalogUnits.AnyAsync(x => x.UnitName == name && x.CugID == dto.CugID && x.UnitID != id))
            throw new ConflictException($"Đơn vị '{name}' đã tồn tại trong nhóm đơn vị này.");

        entity.UnitName = name;
        entity.CugID = dto.CugID;
        entity.IsActived = dto.IsActived;
        await _context.SaveChangesAsync();

        return await GetUnitByIdAsync(entity.UnitID);
    }

    public async Task SoftDeleteUnitAsync(int id)
    {
        var entity = await _context.CatalogUnits.FirstOrDefaultAsync(x => x.UnitID == id)
            ?? throw new NotFoundException("ERR_UNIT_ID_NOT_FOUND", $"Không tìm thấy đơn vị với ID = {id}.");

        entity.IsActived = false;
        await _context.SaveChangesAsync();
    }

    // ==================== 3. CatalogDegree ([CAT.HocVi]) ====================
    public async Task<PagedResult<CatalogDegreeDto>> GetDegreesAsync(PagedQueryDto query)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.CatHocVis.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.Name != null && x.Name.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.HocViID)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CatalogDegreeDto { HocViID = x.HocViID, Name = x.Name })
            .ToListAsync();

        return new PagedResult<CatalogDegreeDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CatalogDegreeDto> GetDegreeByIdAsync(int id)
    {
        var entity = await _context.CatHocVis.AsNoTracking().FirstOrDefaultAsync(x => x.HocViID == id)
            ?? throw new NotFoundException("ERR_DEGREE_ID_NOT_FOUND", $"Không tìm thấy học vị với ID = {id}.");

        return new CatalogDegreeDto { HocViID = entity.HocViID, Name = entity.Name };
    }

    public async Task<CatalogDegreeDto> CreateDegreeAsync(SaveCatalogDegreeDto dto)
    {
        ValidateRequiredText(dto.Name, 100, "ERR_DEGREE_NAME_INVALID", "Tên học vị");
        var name = dto.Name.Trim();

        if (await _context.CatHocVis.AnyAsync(x => x.Name == name))
            throw new ConflictException($"Học vị '{name}' đã tồn tại.");

        var entity = new CatHocVi { Name = name };
        _context.CatHocVis.Add(entity);
        await _context.SaveChangesAsync();

        return new CatalogDegreeDto { HocViID = entity.HocViID, Name = entity.Name };
    }

    public async Task<CatalogDegreeDto> UpdateDegreeAsync(int id, SaveCatalogDegreeDto dto)
    {
        ValidateRequiredText(dto.Name, 100, "ERR_DEGREE_NAME_INVALID", "Tên học vị");
        var entity = await _context.CatHocVis.FirstOrDefaultAsync(x => x.HocViID == id)
            ?? throw new NotFoundException("ERR_DEGREE_ID_NOT_FOUND", $"Không tìm thấy học vị với ID = {id}.");

        var name = dto.Name.Trim();
        if (await _context.CatHocVis.AnyAsync(x => x.Name == name && x.HocViID != id))
            throw new ConflictException($"Học vị '{name}' đã tồn tại.");

        entity.Name = name;
        await _context.SaveChangesAsync();

        return new CatalogDegreeDto { HocViID = entity.HocViID, Name = entity.Name };
    }

    public async Task DeleteDegreeAsync(int id)
    {
        var entity = await _context.CatHocVis.FirstOrDefaultAsync(x => x.HocViID == id)
            ?? throw new NotFoundException("ERR_DEGREE_ID_NOT_FOUND", $"Không tìm thấy học vị với ID = {id}.");

        if (await _context.HrEmployees.AnyAsync(e => e.DegreeID == id))
            throw new ConflictException("Không thể xóa học vị đang được sử dụng bởi nhân viên.");

        _context.CatHocVis.Remove(entity);
        await _context.SaveChangesAsync();
    }

    // ==================== 4. CatalogPosition ([CAT.ChucVu]) ====================
    public async Task<PagedResult<CatalogPositionDto>> GetPositionsAsync(PagedQueryDto query)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.CatChucVus.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.Name.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.ChucVuId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CatalogPositionDto { ChucVuId = x.ChucVuId, Name = x.Name })
            .ToListAsync();

        return new PagedResult<CatalogPositionDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CatalogPositionDto> GetPositionByIdAsync(int id)
    {
        var entity = await _context.CatChucVus.AsNoTracking().FirstOrDefaultAsync(x => x.ChucVuId == id)
            ?? throw new NotFoundException("ERR_POSITION_ID_NOT_FOUND", $"Không tìm thấy chức vụ với ID = {id}.");

        return new CatalogPositionDto { ChucVuId = entity.ChucVuId, Name = entity.Name };
    }

    public async Task<CatalogPositionDto> CreatePositionAsync(SaveCatalogPositionDto dto)
    {
        ValidateRequiredText(dto.Name, 128, "ERR_POSITION_NAME_INVALID", "Tên chức vụ");
        var name = dto.Name.Trim();

        if (await _context.CatChucVus.AnyAsync(x => x.Name == name))
            throw new ConflictException($"Chức vụ '{name}' đã tồn tại.");

        var entity = new CatChucVu { Name = name };
        _context.CatChucVus.Add(entity);
        await _context.SaveChangesAsync();

        return new CatalogPositionDto { ChucVuId = entity.ChucVuId, Name = entity.Name };
    }

    public async Task<CatalogPositionDto> UpdatePositionAsync(int id, SaveCatalogPositionDto dto)
    {
        ValidateRequiredText(dto.Name, 128, "ERR_POSITION_NAME_INVALID", "Tên chức vụ");
        var entity = await _context.CatChucVus.FirstOrDefaultAsync(x => x.ChucVuId == id)
            ?? throw new NotFoundException("ERR_POSITION_ID_NOT_FOUND", $"Không tìm thấy chức vụ với ID = {id}.");

        var name = dto.Name.Trim();
        if (await _context.CatChucVus.AnyAsync(x => x.Name == name && x.ChucVuId != id))
            throw new ConflictException($"Chức vụ '{name}' đã tồn tại.");

        entity.Name = name;
        await _context.SaveChangesAsync();

        return new CatalogPositionDto { ChucVuId = entity.ChucVuId, Name = entity.Name };
    }

    public async Task DeletePositionAsync(int id)
    {
        var entity = await _context.CatChucVus.FirstOrDefaultAsync(x => x.ChucVuId == id)
            ?? throw new NotFoundException("ERR_POSITION_ID_NOT_FOUND", $"Không tìm thấy chức vụ với ID = {id}.");

        var isInUse = await _context.HrEmployees.AnyAsync(e => e.PositionID == id)
            || await _context.HrEmployeeEmployments.AnyAsync(e => e.PositionID == id)
            || await _context.HrEmployeeEmploymentConcurrentPositions.AnyAsync(c => c.PositionID == id)
            || await _context.HrEmployeeWorkHistories.AnyAsync(w => w.PositionID == id);

        if (isInUse)
            throw new ConflictException("Không thể xóa chức vụ đang được sử dụng trong hồ sơ nhân sự.");

        _context.CatChucVus.Remove(entity);
        await _context.SaveChangesAsync();
    }

    // ==================== 5. HrTrainingClassification ====================
    public async Task<PagedResult<CodeNameCatalogDto>> GetTrainingClassificationsAsync(PagedQueryDto query)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.HrTrainingClassifications.AsNoTracking().AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(x => x.IsActived == true);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.TrainingClassificationCode.Contains(kw) || x.TrainingClassificationName.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.TrainingClassificationID)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CodeNameCatalogDto
            {
                Id = x.TrainingClassificationID,
                Code = x.TrainingClassificationCode,
                Name = x.TrainingClassificationName,
                IsActived = x.IsActived
            })
            .ToListAsync();

        return new PagedResult<CodeNameCatalogDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CodeNameCatalogDto> GetTrainingClassificationByIdAsync(int id)
    {
        var entity = await _context.HrTrainingClassifications.AsNoTracking()
            .FirstOrDefaultAsync(x => x.TrainingClassificationID == id)
            ?? throw new NotFoundException("ERR_TRAINING_CLASSIFICATION_ID_NOT_FOUND", $"Không tìm thấy xếp loại đào tạo với ID = {id}.");

        return new CodeNameCatalogDto
        {
            Id = entity.TrainingClassificationID,
            Code = entity.TrainingClassificationCode,
            Name = entity.TrainingClassificationName,
            IsActived = entity.IsActived
        };
    }

    public async Task<CodeNameCatalogDto> CreateTrainingClassificationAsync(SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_TRAINING_CLASSIFICATION_CODE_INVALID", "ERR_TRAINING_CLASSIFICATION_NAME_INVALID");
        var code = dto.Code.Trim();
        if (await _context.HrTrainingClassifications.AnyAsync(x => x.TrainingClassificationCode == code))
            throw new ConflictException($"Mã xếp loại đào tạo '{code}' đã tồn tại.");

        var entity = new HrTrainingClassification
        {
            TrainingClassificationCode = code,
            TrainingClassificationName = dto.Name.Trim(),
            IsActived = dto.IsActived
        };
        _context.HrTrainingClassifications.Add(entity);
        await _context.SaveChangesAsync();

        return await GetTrainingClassificationByIdAsync(entity.TrainingClassificationID);
    }

    public async Task<CodeNameCatalogDto> UpdateTrainingClassificationAsync(int id, SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_TRAINING_CLASSIFICATION_CODE_INVALID", "ERR_TRAINING_CLASSIFICATION_NAME_INVALID");
        var entity = await _context.HrTrainingClassifications.FirstOrDefaultAsync(x => x.TrainingClassificationID == id)
            ?? throw new NotFoundException("ERR_TRAINING_CLASSIFICATION_ID_NOT_FOUND", $"Không tìm thấy xếp loại đào tạo với ID = {id}.");

        var code = dto.Code.Trim();
        if (await _context.HrTrainingClassifications.AnyAsync(x => x.TrainingClassificationCode == code && x.TrainingClassificationID != id))
            throw new ConflictException($"Mã xếp loại đào tạo '{code}' đã tồn tại.");

        entity.TrainingClassificationCode = code;
        entity.TrainingClassificationName = dto.Name.Trim();
        entity.IsActived = dto.IsActived;
        await _context.SaveChangesAsync();

        return await GetTrainingClassificationByIdAsync(entity.TrainingClassificationID);
    }

    public async Task SoftDeleteTrainingClassificationAsync(int id)
    {
        var entity = await _context.HrTrainingClassifications.FirstOrDefaultAsync(x => x.TrainingClassificationID == id)
            ?? throw new NotFoundException("ERR_TRAINING_CLASSIFICATION_ID_NOT_FOUND", $"Không tìm thấy xếp loại đào tạo với ID = {id}.");

        entity.IsActived = false;
        await _context.SaveChangesAsync();
    }

    // ==================== 6. HrSalaryRank ====================
    public async Task<PagedResult<CodeNameCatalogDto>> GetSalaryRanksAsync(PagedQueryDto query)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.HrSalaryRanks.AsNoTracking().AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(x => x.IsActived == true);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.SalaryRankCode.Contains(kw) || x.SalaryRankName.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SalaryRankID)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CodeNameCatalogDto { Id = x.SalaryRankID, Code = x.SalaryRankCode, Name = x.SalaryRankName, IsActived = x.IsActived })
            .ToListAsync();

        return new PagedResult<CodeNameCatalogDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CodeNameCatalogDto> GetSalaryRankByIdAsync(int id)
    {
        var entity = await _context.HrSalaryRanks.AsNoTracking().FirstOrDefaultAsync(x => x.SalaryRankID == id)
            ?? throw new NotFoundException("ERR_SALARY_RANK_ID_NOT_FOUND", $"Không tìm thấy ngạch lương với ID = {id}.");

        return new CodeNameCatalogDto { Id = entity.SalaryRankID, Code = entity.SalaryRankCode, Name = entity.SalaryRankName, IsActived = entity.IsActived };
    }

    public async Task<CodeNameCatalogDto> CreateSalaryRankAsync(SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_SALARY_RANK_CODE_INVALID", "ERR_SALARY_RANK_NAME_INVALID");
        var code = dto.Code.Trim();
        if (await _context.HrSalaryRanks.AnyAsync(x => x.SalaryRankCode == code))
            throw new ConflictException($"Mã ngạch lương '{code}' đã tồn tại.");

        var entity = new HrSalaryRank { SalaryRankCode = code, SalaryRankName = dto.Name.Trim(), IsActived = dto.IsActived };
        _context.HrSalaryRanks.Add(entity);
        await _context.SaveChangesAsync();

        return await GetSalaryRankByIdAsync(entity.SalaryRankID);
    }

    public async Task<CodeNameCatalogDto> UpdateSalaryRankAsync(int id, SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_SALARY_RANK_CODE_INVALID", "ERR_SALARY_RANK_NAME_INVALID");
        var entity = await _context.HrSalaryRanks.FirstOrDefaultAsync(x => x.SalaryRankID == id)
            ?? throw new NotFoundException("ERR_SALARY_RANK_ID_NOT_FOUND", $"Không tìm thấy ngạch lương với ID = {id}.");

        var code = dto.Code.Trim();
        if (await _context.HrSalaryRanks.AnyAsync(x => x.SalaryRankCode == code && x.SalaryRankID != id))
            throw new ConflictException($"Mã ngạch lương '{code}' đã tồn tại.");

        entity.SalaryRankCode = code;
        entity.SalaryRankName = dto.Name.Trim();
        entity.IsActived = dto.IsActived;
        await _context.SaveChangesAsync();

        return await GetSalaryRankByIdAsync(entity.SalaryRankID);
    }

    public async Task SoftDeleteSalaryRankAsync(int id)
    {
        var entity = await _context.HrSalaryRanks.FirstOrDefaultAsync(x => x.SalaryRankID == id)
            ?? throw new NotFoundException("ERR_SALARY_RANK_ID_NOT_FOUND", $"Không tìm thấy ngạch lương với ID = {id}.");

        entity.IsActived = false;
        await _context.SaveChangesAsync();
    }

    // ==================== 7. HrSalaryGroup ====================
    public async Task<PagedResult<CodeNameCatalogDto>> GetSalaryGroupsAsync(PagedQueryDto query)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.HrSalaryGroups.AsNoTracking().AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(x => x.IsActived == true);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.SalaryGroupCode.Contains(kw) || x.SalaryGroupName.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SalaryGroupID)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CodeNameCatalogDto { Id = x.SalaryGroupID, Code = x.SalaryGroupCode, Name = x.SalaryGroupName, IsActived = x.IsActived })
            .ToListAsync();

        return new PagedResult<CodeNameCatalogDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CodeNameCatalogDto> GetSalaryGroupByIdAsync(int id)
    {
        var entity = await _context.HrSalaryGroups.AsNoTracking().FirstOrDefaultAsync(x => x.SalaryGroupID == id)
            ?? throw new NotFoundException("ERR_SALARY_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm lương với ID = {id}.");

        return new CodeNameCatalogDto { Id = entity.SalaryGroupID, Code = entity.SalaryGroupCode, Name = entity.SalaryGroupName, IsActived = entity.IsActived };
    }

    public async Task<CodeNameCatalogDto> CreateSalaryGroupAsync(SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_SALARY_GROUP_CODE_INVALID", "ERR_SALARY_GROUP_NAME_INVALID");
        var code = dto.Code.Trim();
        if (await _context.HrSalaryGroups.AnyAsync(x => x.SalaryGroupCode == code))
            throw new ConflictException($"Mã nhóm lương '{code}' đã tồn tại.");

        var entity = new HrSalaryGroup { SalaryGroupCode = code, SalaryGroupName = dto.Name.Trim(), IsActived = dto.IsActived };
        _context.HrSalaryGroups.Add(entity);
        await _context.SaveChangesAsync();

        return await GetSalaryGroupByIdAsync(entity.SalaryGroupID);
    }

    public async Task<CodeNameCatalogDto> UpdateSalaryGroupAsync(int id, SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_SALARY_GROUP_CODE_INVALID", "ERR_SALARY_GROUP_NAME_INVALID");
        var entity = await _context.HrSalaryGroups.FirstOrDefaultAsync(x => x.SalaryGroupID == id)
            ?? throw new NotFoundException("ERR_SALARY_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm lương với ID = {id}.");

        var code = dto.Code.Trim();
        if (await _context.HrSalaryGroups.AnyAsync(x => x.SalaryGroupCode == code && x.SalaryGroupID != id))
            throw new ConflictException($"Mã nhóm lương '{code}' đã tồn tại.");

        entity.SalaryGroupCode = code;
        entity.SalaryGroupName = dto.Name.Trim();
        entity.IsActived = dto.IsActived;
        await _context.SaveChangesAsync();

        return await GetSalaryGroupByIdAsync(entity.SalaryGroupID);
    }

    public async Task SoftDeleteSalaryGroupAsync(int id)
    {
        var entity = await _context.HrSalaryGroups.FirstOrDefaultAsync(x => x.SalaryGroupID == id)
            ?? throw new NotFoundException("ERR_SALARY_GROUP_ID_NOT_FOUND", $"Không tìm thấy nhóm lương với ID = {id}.");

        entity.IsActived = false;
        await _context.SaveChangesAsync();
    }

    // ==================== 8. HrSalaryStep ====================
    public async Task<PagedResult<CodeNameCatalogDto>> GetSalaryStepsAsync(PagedQueryDto query)
    {
        var (page, pageSize) = NormalizePaging(query);
        var q = _context.HrSalarySteps.AsNoTracking().AsQueryable();

        if (query.IncludeInactive != true)
            q = q.Where(x => x.IsActived == true);

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var kw = query.Keyword.Trim();
            q = q.Where(x => x.SalaryStepCode.Contains(kw) || x.SalaryStepName.Contains(kw));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SalaryStepID)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new CodeNameCatalogDto { Id = x.SalaryStepID, Code = x.SalaryStepCode, Name = x.SalaryStepName, IsActived = x.IsActived })
            .ToListAsync();

        return new PagedResult<CodeNameCatalogDto> { Items = items, TotalCount = total, Page = page, PageSize = pageSize };
    }

    public async Task<CodeNameCatalogDto> GetSalaryStepByIdAsync(int id)
    {
        var entity = await _context.HrSalarySteps.AsNoTracking().FirstOrDefaultAsync(x => x.SalaryStepID == id)
            ?? throw new NotFoundException("ERR_SALARY_STEP_ID_NOT_FOUND", $"Không tìm thấy bậc lương với ID = {id}.");

        return new CodeNameCatalogDto { Id = entity.SalaryStepID, Code = entity.SalaryStepCode, Name = entity.SalaryStepName, IsActived = entity.IsActived };
    }

    public async Task<CodeNameCatalogDto> CreateSalaryStepAsync(SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_SALARY_STEP_CODE_INVALID", "ERR_SALARY_STEP_NAME_INVALID");
        var code = dto.Code.Trim();
        if (await _context.HrSalarySteps.AnyAsync(x => x.SalaryStepCode == code))
            throw new ConflictException($"Mã bậc lương '{code}' đã tồn tại.");

        var entity = new HrSalaryStep { SalaryStepCode = code, SalaryStepName = dto.Name.Trim(), IsActived = dto.IsActived };
        _context.HrSalarySteps.Add(entity);
        await _context.SaveChangesAsync();

        return await GetSalaryStepByIdAsync(entity.SalaryStepID);
    }

    public async Task<CodeNameCatalogDto> UpdateSalaryStepAsync(int id, SaveCodeNameCatalogDto dto)
    {
        ValidateCodeAndName(dto, "ERR_SALARY_STEP_CODE_INVALID", "ERR_SALARY_STEP_NAME_INVALID");
        var entity = await _context.HrSalarySteps.FirstOrDefaultAsync(x => x.SalaryStepID == id)
            ?? throw new NotFoundException("ERR_SALARY_STEP_ID_NOT_FOUND", $"Không tìm thấy bậc lương với ID = {id}.");

        var code = dto.Code.Trim();
        if (await _context.HrSalarySteps.AnyAsync(x => x.SalaryStepCode == code && x.SalaryStepID != id))
            throw new ConflictException($"Mã bậc lương '{code}' đã tồn tại.");

        entity.SalaryStepCode = code;
        entity.SalaryStepName = dto.Name.Trim();
        entity.IsActived = dto.IsActived;
        await _context.SaveChangesAsync();

        return await GetSalaryStepByIdAsync(entity.SalaryStepID);
    }

    public async Task SoftDeleteSalaryStepAsync(int id)
    {
        var entity = await _context.HrSalarySteps.FirstOrDefaultAsync(x => x.SalaryStepID == id)
            ?? throw new NotFoundException("ERR_SALARY_STEP_ID_NOT_FOUND", $"Không tìm thấy bậc lương với ID = {id}.");

        entity.IsActived = false;
        await _context.SaveChangesAsync();
    }
}
