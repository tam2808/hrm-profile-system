using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Profile.API.Models.Entities;

using HRM.Profile.API.Common;
using MajorAuditedEntity = HRM.Profile.API.Data.MajorAuditedEntity;

[Table("roles", Schema = "dbo")]
public class Role
{
    [Key]
    [Column("roleID")]
    public int RoleID { get; set; }

    [Required]
    [MaxLength(32)]
    [Column("roleCode")]
    public string RoleCode { get; set; } = string.Empty;

    [MaxLength(64)]
    [Column("roleName")]
    public string? RoleName { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}

[Table("hrEmployees", Schema = "dbo")]
public class HrEmployee : MajorAuditedEntity
{
    [Key]
    [Column("employeeID")]
    public int EmployeeID { get; set; }

    [Required]
    [MaxLength(32)]
    [Column("employeeCode")]
    public string EmployeeCode { get; set; } = string.Empty;

    [MaxLength(128)]
    [Column("fullName")]
    public string? FullName { get; set; }

    [Column("dateOfBirth", TypeName = "date")]
    public DateTime? DateOfBirth { get; set; }

    [Column("genderID")]
    public int? GenderID { get; set; }

    [Column("degreeID")]
    public int? DegreeID { get; set; }

    [Column("unitID")]
    public int? UnitID { get; set; }

    [Column("positionID")]
    public int? PositionID { get; set; }

    [MaxLength(20)]
    [Column("phone")]
    public string? Phone { get; set; }

    [MaxLength(128)]
    [Column("email")]
    public string? Email { get; set; }

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;

    [Column("createdBy")]
    public int? CreatedBy { get; set; }

    [Column("createdAt")]
    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    [Column("updatedBy")]
    public int? UpdatedBy { get; set; }

    [Column("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    [Column("deletedAt")]
    public DateTime? DeletedAt { get; set; }

    [ForeignKey(nameof(DegreeID))]
    public CatHocVi? Degree { get; set; }

    [ForeignKey(nameof(UnitID))]
    public CatalogUnit? Unit { get; set; }

    [ForeignKey(nameof(PositionID))]
    public CatChucVu? Position { get; set; }

    public ICollection<HrEmployeeEmployment> Employments { get; set; } = new List<HrEmployeeEmployment>();
    public ICollection<HrEmployeeWorkHistory> WorkHistories { get; set; } = new List<HrEmployeeWorkHistory>();
    public ICollection<HrEmployeeSalary> Salaries { get; set; } = new List<HrEmployeeSalary>();
}

[Table("users", Schema = "dbo")]
public class User : MajorAuditedEntity
{
    [Key]
    [Column("userID")]
    public int UserID { get; set; }

    [Required]
    [MaxLength(64)]
    [Column("username")]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    [Column("passwordHash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(128)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(128)]
    [Column("fullName")]
    public string? FullName { get; set; }

    [Column("roleID")]
    public int RoleID { get; set; }

    [Column("employeeID")]
    public int? EmployeeID { get; set; }

    [MaxLength(512)]
    [Column("refreshToken")]
    public string? RefreshToken { get; set; }

    [Column("refreshTokenExpiry")]
    public DateTime? RefreshTokenExpiry { get; set; }

    [Column("isActived")]
    public bool? IsActived { get; set; } = true;

    [Column("createdAt")]
    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    [ForeignKey(nameof(RoleID))]
    public Role? Role { get; set; }

    [ForeignKey(nameof(EmployeeID))]
    public HrEmployee? Employee { get; set; }
}
