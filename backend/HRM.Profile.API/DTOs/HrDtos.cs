namespace HRM.Profile.API.DTOs;

// ==================== HrEmployees ====================
public class HrEmployeeQueryDto : PagedQueryDto
{
    public int? UnitID { get; set; }
    public int? PositionID { get; set; }
    public int? DegreeID { get; set; }
}

public class HrEmployeeDto
{
    public int EmployeeID { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int? GenderID { get; set; }
    public int? DegreeID { get; set; }
    public string? DegreeName { get; set; }
    public int? UnitID { get; set; }
    public string? UnitName { get; set; }
    public int? PositionID { get; set; }
    public string? PositionName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool? IsActived { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class SaveHrEmployeeDto
{
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public int? GenderID { get; set; }
    public int? DegreeID { get; set; }
    public int? UnitID { get; set; }
    public int? PositionID { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActived { get; set; } = true;
}

// ==================== HrEmployeeWorkHistory ====================
public class WorkHistoryQueryDto : PagedQueryDto
{
    public int? EmployeeID { get; set; }
}

public class HrEmployeeWorkHistoryDto
{
    public int WorkHistoryID { get; set; }
    public int EmployeeID { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeFullName { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int PositionID { get; set; }
    public string? PositionName { get; set; }
    public string? DecisionFileName { get; set; }
    public string? DecisionFilePath { get; set; }
    public byte IsActived { get; set; }
    public int CreatedBy { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class SaveHrEmployeeWorkHistoryDto
{
    public int EmployeeID { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public int PositionID { get; set; }
    public string? DecisionFileName { get; set; }
    public string? DecisionFilePath { get; set; }
}

// ==================== HrEmployeeEmployment & ConcurrentPositions ====================
public class ConcurrentPositionItemDto
{
    public int PositionID { get; set; }
    public string PositionName { get; set; } = string.Empty;
}

public class HrEmployeeEmploymentDto
{
    public int EmploymentID { get; set; }
    public int EmployeeID { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeFullName { get; set; }
    public int PositionID { get; set; }
    public string? PositionName { get; set; }
    public bool? IsActived { get; set; }
    public List<int> ConcurrentPositionIDs { get; set; } = new();
    public List<ConcurrentPositionItemDto> ConcurrentPositions { get; set; } = new();
}

public class SaveHrEmployeeEmploymentDto
{
    public int EmployeeID { get; set; }
    public int PositionID { get; set; }
    public bool IsActived { get; set; } = true;
    public List<int> ConcurrentPositionIDs { get; set; } = new();
}

// ==================== HrEmployeeSalary ====================
public class HrEmployeeSalaryDto
{
    public int SalaryID { get; set; }
    public int EmployeeID { get; set; }
    public string? EmployeeFullName { get; set; }
    public int SalaryRankID { get; set; }
    public string? SalaryRankName { get; set; }
    public int? SalaryGroupID { get; set; }
    public string? SalaryGroupName { get; set; }
    public int SalaryStepID { get; set; }
    public string? SalaryStepName { get; set; }
    public DateTime BenefitStartDate { get; set; }
    public bool? IsActived { get; set; }
}

public class SaveHrEmployeeSalaryDto
{
    public int EmployeeID { get; set; }
    public int SalaryRankID { get; set; }
    public int? SalaryGroupID { get; set; }
    public int SalaryStepID { get; set; }
    public DateTime BenefitStartDate { get; set; }
    public bool IsActived { get; set; } = true;
}

// ==================== HrLeaveRequest (Nghỉ phép) ====================
public class LeaveRequestQueryDto : PagedQueryDto
{
    public int? EmployeeID { get; set; }
    /// <summary>0=Chờ duyệt, 1=Đã duyệt, 2=Từ chối, 3=Đã hủy</summary>
    public int? Status { get; set; }
    public int? LeaveType { get; set; }
}

public class HrLeaveRequestDto
{
    public int LeaveID { get; set; }
    public int EmployeeID { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeFullName { get; set; }
    public int LeaveType { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int NumberOfDays { get; set; }
    public string? Reason { get; set; }
    public int Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int? ApproverID { get; set; }
    public string? ApproverName { get; set; }
    public string? ApproverNote { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? CreatedAt { get; set; }
}

public class SaveHrLeaveRequestDto
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn nhân viên nghỉ phép.")]
    public int EmployeeID { get; set; }

    [System.ComponentModel.DataAnnotations.Range(1, 4, ErrorMessage = "Loại nghỉ phép không hợp lệ.")]
    public int LeaveType { get; set; } = 1;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu.")]
    public DateTime FromDate { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn ngày kết thúc.")]
    public DateTime ToDate { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(500)]
    public string? Reason { get; set; }
}

public class LeaveDecisionDto
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Vui lòng chọn quyết định duyệt/từ chối.")]
    public bool Approve { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(500)]
    public string? Note { get; set; }
}

// ==================== Excel Import / Audit ====================
public class EmployeeImportResultDto
{
    public int SuccessCount { get; set; }
    public int ErrorCount => Errors.Count;
    public List<EmployeeImportRowErrorDto> Errors { get; set; } = new();
}

public class EmployeeImportRowErrorDto
{
    public int Row { get; set; }
    public string? EmployeeCode { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class AuditLogDto
{
    public long AuditID { get; set; }
    public int? UserID { get; set; }
    public string? Username { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string? RecordID { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? ChangedColumns { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime Timestamp { get; set; }
}

public class AuditLogQueryDto : PagedQueryDto
{
    public string? TableName { get; set; }
    public string? Action { get; set; }
    // Keyword được kế thừa từ PagedQueryDto
}
