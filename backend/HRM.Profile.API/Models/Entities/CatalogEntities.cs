using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Profile.API.Models.Entities;

[Table("catalogUnitGroup", Schema = "dbo")]
public class CatalogUnitGroup
{
    [Key]
    [Column("cugID")]
    public int CugID { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("cugName")]
    public string CugName { get; set; } = string.Empty;

    [Column("cugActived")]
    public bool CugActived { get; set; } = true;

    public ICollection<CatalogUnit> Units { get; set; } = new List<CatalogUnit>();
}

[Table("catalogUnit", Schema = "dbo")]
public class CatalogUnit
{
    [Key]
    [Column("unitID")]
    public int UnitID { get; set; }

    [Required]
    [MaxLength(128)]
    [Column("unitName")]
    public string UnitName { get; set; } = string.Empty;

    [Column("cugID")]
    public int CugID { get; set; }

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;

    [ForeignKey(nameof(CugID))]
    public CatalogUnitGroup? UnitGroup { get; set; }
}

[Table("CAT.HocVi", Schema = "dbo")]
public class CatHocVi
{
    [Key]
    [Column("HocViID")]
    public int HocViID { get; set; }

    [MaxLength(100)]
    [Column("Name")]
    public string? Name { get; set; }
}

[Table("CAT.ChucVu", Schema = "dbo")]
public class CatChucVu
{
    [Key]
    [Column("ChucVuId")]
    public int ChucVuId { get; set; }

    [Required]
    [MaxLength(128)]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;
}

[Table("hrTrainingClassification", Schema = "dbo")]
public class HrTrainingClassification
{
    [Key]
    [Column("trainingClassificationID")]
    public int TrainingClassificationID { get; set; }

    [Required]
    [MaxLength(32)]
    [Column("trainingClassificationCode")]
    public string TrainingClassificationCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    [Column("trainingClassificationName")]
    public string TrainingClassificationName { get; set; } = string.Empty;

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;
}

[Table("hrSalaryRank", Schema = "dbo")]
public class HrSalaryRank
{
    [Key]
    [Column("salaryRankID")]
    public int SalaryRankID { get; set; }

    [Required]
    [MaxLength(32)]
    [Column("salaryRankCode")]
    public string SalaryRankCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    [Column("salaryRankName")]
    public string SalaryRankName { get; set; } = string.Empty;

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;
}

[Table("hrSalaryGroup", Schema = "dbo")]
public class HrSalaryGroup
{
    [Key]
    [Column("salaryGroupID")]
    public int SalaryGroupID { get; set; }

    [Required]
    [MaxLength(32)]
    [Column("salaryGroupCode")]
    public string SalaryGroupCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    [Column("salaryGroupName")]
    public string SalaryGroupName { get; set; } = string.Empty;

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;
}

[Table("hrSalaryStep", Schema = "dbo")]
public class HrSalaryStep
{
    [Key]
    [Column("salaryStepID")]
    public int SalaryStepID { get; set; }

    [Required]
    [MaxLength(32)]
    [Column("salaryStepCode")]
    public string SalaryStepCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    [Column("salaryStepName")]
    public string SalaryStepName { get; set; } = string.Empty;

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;
}
