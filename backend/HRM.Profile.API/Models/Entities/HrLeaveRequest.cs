using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MajorAuditedEntity = HRM.Profile.API.Data.MajorAuditedEntity;

namespace HRM.Profile.API.Models.Entities;

[Table("hrLeaveRequests", Schema = "dbo")]
public class HrLeaveRequest : MajorAuditedEntity
{
    [Key]
    [Column("leaveID")]
    public int LeaveID { get; set; }

    [Column("employeeID")]
    public int EmployeeID { get; set; }

    /// <summary>1=Nghỉ phép năm, 2=Nghỉ ốm, 3=Nghỉ không lương, 4=Nghỉ thai sản</summary>
    [Column("leaveType")]
    public int LeaveType { get; set; } = 1;

    [Column("fromDate", TypeName = "date")]
    public DateTime FromDate { get; set; }

    [Column("toDate", TypeName = "date")]
    public DateTime ToDate { get; set; }

    [MaxLength(500)]
    [Column("reason")]
    public string? Reason { get; set; }

    /// <summary>0=Chờ duyệt, 1=Đã duyệt, 2=Từ chối, 3=Đã hủy</summary>
    [Column("status")]
    public int Status { get; set; } = 0;

    [Column("approverID")]
    public int? ApproverID { get; set; }

    [MaxLength(500)]
    [Column("approverNote")]
    public string? ApproverNote { get; set; }

    [Column("approvedAt")]
    public DateTime? ApprovedAt { get; set; }

    [Column("createdBy")]
    public int? CreatedBy { get; set; }

    [Column("createdAt")]
    public DateTime? CreatedAt { get; set; } = DateTime.Now;

    [Column("updatedBy")]
    public int? UpdatedBy { get; set; }

    [Column("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey(nameof(EmployeeID))]
    public HrEmployee? Employee { get; set; }
}

[Table("auditLogs", Schema = "dbo")]
public class AuditLog
{
    [Key]
    [Column("auditID")]
    public long AuditID { get; set; }

    [Column("userID")]
    public int? UserID { get; set; }

    [MaxLength(64)]
    [Column("username")]
    public string? Username { get; set; }

    [MaxLength(64)]
    [Column("tableName")]
    public string TableName { get; set; } = string.Empty;

    [MaxLength(32)]
    [Column("recordID")]
    public string? RecordID { get; set; }

    /// <summary>CREATE / UPDATE / DELETE</summary>
    [MaxLength(16)]
    [Column("action")]
    public string Action { get; set; } = string.Empty;

    [MaxLength(256)]
    [Column("changedColumns")]
    public string? ChangedColumns { get; set; }

    [Column("oldValues")]
    public string? OldValues { get; set; }

    [Column("newValues")]
    public string? NewValues { get; set; }

    [Column("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
