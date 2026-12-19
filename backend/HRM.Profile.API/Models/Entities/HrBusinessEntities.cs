using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MajorAuditedEntity = HRM.Profile.API.Data.MajorAuditedEntity;

namespace HRM.Profile.API.Models.Entities;

[Table("hrEmployeeEmployment", Schema = "dbo")]
public class HrEmployeeEmployment : MajorAuditedEntity
{
    [Key]
    [Column("employmentID")]
    public int EmploymentID { get; set; }

    [Column("employeeID")]
    public int EmployeeID { get; set; }

    [Column("positionID")]
    public int PositionID { get; set; }

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;

    [ForeignKey(nameof(EmployeeID))]
    public HrEmployee? Employee { get; set; }

    [ForeignKey(nameof(PositionID))]
    public CatChucVu? Position { get; set; }

    public ICollection<HrEmployeeEmploymentConcurrentPosition> ConcurrentPositions { get; set; }
        = new List<HrEmployeeEmploymentConcurrentPosition>();
}

[Table("hrEmployeeEmploymentConcurrentPositions", Schema = "dbo")]
public class HrEmployeeEmploymentConcurrentPosition
{
    [Column("employmentID")]
    public int EmploymentID { get; set; }

    [Column("positionID")]
    public int PositionID { get; set; }

    [ForeignKey(nameof(EmploymentID))]
    public HrEmployeeEmployment? Employment { get; set; }

    [ForeignKey(nameof(PositionID))]
    public CatChucVu? Position { get; set; }
}

[Table("hrEmployeeWorkHistory", Schema = "dbo")]
public class HrEmployeeWorkHistory : MajorAuditedEntity
{
    [Key]
    [Column("workHistoryID")]
    public int WorkHistoryID { get; set; }

    [Column("employeeID")]
    public int EmployeeID { get; set; }

    [Column("fromDate")]
    public DateTime FromDate { get; set; }

    [Column("toDate")]
    public DateTime? ToDate { get; set; }

    [Required]
    [MaxLength(256)]
    [Column("unitName")]
    public string UnitName { get; set; } = string.Empty;

    [Column("positionID")]
    public int PositionID { get; set; }

    [MaxLength(256)]
    [Column("decisionFileName")]
    public string? DecisionFileName { get; set; }

    [MaxLength(512)]
    [Column("decisionFilePath")]
    public string? DecisionFilePath { get; set; }

    [Column("isActived")]
    public byte IsActived { get; set; } = 1;

    [Column("createdBy")]
    public int CreatedBy { get; set; }

    [Column("createdAt")]
    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    [Column("updatedBy")]
    public int? UpdatedBy { get; set; }

    [Column("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    [Column("deletedBy")]
    public int? DeletedBy { get; set; }

    [Column("deletedAt")]
    public DateTime? DeletedAt { get; set; }

    [ForeignKey(nameof(EmployeeID))]
    public HrEmployee? Employee { get; set; }

    [ForeignKey(nameof(PositionID))]
    public CatChucVu? Position { get; set; }
}

[Table("hrEmployeeSalary", Schema = "dbo")]
public class HrEmployeeSalary : MajorAuditedEntity
{
    [Key]
    [Column("salaryID")]
    public int SalaryID { get; set; }

    [Column("employeeID")]
    public int EmployeeID { get; set; }

    [Column("salaryRankID")]
    public int SalaryRankID { get; set; }

    [Column("salaryGroupID")]
    public int? SalaryGroupID { get; set; }

    [Column("salaryStepID")]
    public int SalaryStepID { get; set; }

    [Column("benefitStartDate")]
    public DateTime BenefitStartDate { get; set; }

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;

    [ForeignKey(nameof(EmployeeID))]
    public HrEmployee? Employee { get; set; }

    [ForeignKey(nameof(SalaryRankID))]
    public HrSalaryRank? SalaryRank { get; set; }

    [ForeignKey(nameof(SalaryGroupID))]
    public HrSalaryGroup? SalaryGroup { get; set; }

    [ForeignKey(nameof(SalaryStepID))]
    public HrSalaryStep? SalaryStep { get; set; }
}
