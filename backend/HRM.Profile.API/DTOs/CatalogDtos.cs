namespace HRM.Profile.API.DTOs;

public class PagedQueryDto
{
    public string? Keyword { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IncludeInactive { get; set; } = false;
}

// 1. CatalogUnitGroup
public class CatalogUnitGroupDto
{
    public int CugID { get; set; }
    public string CugName { get; set; } = string.Empty;
    public bool CugActived { get; set; }
}

public class SaveCatalogUnitGroupDto
{
    public string CugName { get; set; } = string.Empty;
    public bool CugActived { get; set; } = true;
}

// 2. CatalogUnit
public class CatalogUnitDto
{
    public int UnitID { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int CugID { get; set; }
    public string? CugName { get; set; }
    public bool? IsActived { get; set; }
}

public class SaveCatalogUnitDto
{
    public string UnitName { get; set; } = string.Empty;
    public int CugID { get; set; }
    public bool IsActived { get; set; } = true;
}

// 3. CatalogDegree ([CAT.HocVi])
public class CatalogDegreeDto
{
    public int HocViID { get; set; }
    public string? Name { get; set; }
}

public class SaveCatalogDegreeDto
{
    public string Name { get; set; } = string.Empty;
}

// 4. CatalogPosition ([CAT.ChucVu])
public class CatalogPositionDto
{
    public int ChucVuId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class SaveCatalogPositionDto
{
    public string Name { get; set; } = string.Empty;
}

// 5-8. Code + Name Catalogs (TrainingClassification, SalaryRank, SalaryGroup, SalaryStep)
public class CodeNameCatalogDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool? IsActived { get; set; }
}

public class SaveCodeNameCatalogDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActived { get; set; } = true;
}
