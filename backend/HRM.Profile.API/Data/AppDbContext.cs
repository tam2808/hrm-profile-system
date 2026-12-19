using HRM.Profile.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HRM.Profile.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // 1. Bảng danh mục & nghiệp vụ gốc
    public DbSet<CatalogUnitGroup> CatalogUnitGroups => Set<CatalogUnitGroup>();
    public DbSet<CatalogUnit> CatalogUnits => Set<CatalogUnit>();
    public DbSet<CatHocVi> CatHocVis => Set<CatHocVi>();
    public DbSet<CatChucVu> CatChucVus => Set<CatChucVu>();
    public DbSet<HrTrainingClassification> HrTrainingClassifications => Set<HrTrainingClassification>();
    public DbSet<HrSalaryRank> HrSalaryRanks => Set<HrSalaryRank>();
    public DbSet<HrSalaryGroup> HrSalaryGroups => Set<HrSalaryGroup>();
    public DbSet<HrSalaryStep> HrSalarySteps => Set<HrSalaryStep>();

    // 2. Bảng trục trung tâm
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<HrEmployee> HrEmployees => Set<HrEmployee>();
    public DbSet<User> Users => Set<User>();

    // 3. Bảng nghiệp vụ nhân sự
    public DbSet<HrEmployeeEmployment> HrEmployeeEmployments => Set<HrEmployeeEmployment>();
    public DbSet<HrEmployeeEmploymentConcurrentPosition> HrEmployeeEmploymentConcurrentPositions
        => Set<HrEmployeeEmploymentConcurrentPosition>();
    public DbSet<HrEmployeeWorkHistory> HrEmployeeWorkHistories => Set<HrEmployeeWorkHistory>();
    public DbSet<HrEmployeeSalary> HrEmployeeSalaries => Set<HrEmployeeSalary>();
    public DbSet<HrLeaveRequest> HrLeaveRequests => Set<HrLeaveRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Khóa chính kết hợp cho bảng kiêm nhiệm chức vụ
        modelBuilder.Entity<HrEmployeeEmploymentConcurrentPosition>(entity =>
        {
            entity.HasKey(e => new { e.EmploymentID, e.PositionID });

            entity.HasOne(e => e.Employment)
                .WithMany(emp => emp.ConcurrentPositions)
                .HasForeignKey(e => e.EmploymentID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Position)
                .WithMany()
                .HasForeignKey(e => e.PositionID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.RoleCode).IsUnique();
        });

        modelBuilder.Entity<HrEmployee>(entity =>
        {
            entity.HasIndex(e => e.EmployeeCode).IsUnique();

            entity.HasOne(e => e.Degree)
                .WithMany()
                .HasForeignKey(e => e.DegreeID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Unit)
                .WithMany()
                .HasForeignKey(e => e.UnitID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Position)
                .WithMany()
                .HasForeignKey(e => e.PositionID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(e => e.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(e => e.RoleID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Employee)
                .WithMany()
                .HasForeignKey(e => e.EmployeeID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CatalogUnit>(entity =>
        {
            entity.HasOne(e => e.UnitGroup)
                .WithMany(g => g.Units)
                .HasForeignKey(e => e.CugID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HrEmployeeEmployment>(entity =>
        {
            entity.HasOne(e => e.Employee)
                .WithMany(emp => emp.Employments)
                .HasForeignKey(e => e.EmployeeID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Position)
                .WithMany()
                .HasForeignKey(e => e.PositionID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HrEmployeeWorkHistory>(entity =>
        {
            entity.HasOne(e => e.Employee)
                .WithMany(emp => emp.WorkHistories)
                .HasForeignKey(e => e.EmployeeID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Position)
                .WithMany()
                .HasForeignKey(e => e.PositionID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HrEmployeeSalary>(entity =>
        {
            entity.HasOne(e => e.Employee)
                .WithMany(emp => emp.Salaries)
                .HasForeignKey(e => e.EmployeeID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.SalaryRank)
                .WithMany()
                .HasForeignKey(e => e.SalaryRankID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.SalaryGroup)
                .WithMany()
                .HasForeignKey(e => e.SalaryGroupID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.SalaryStep)
                .WithMany()
                .HasForeignKey(e => e.SalaryStepID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<HrLeaveRequest>(entity =>
        {
            entity.HasOne(e => e.Employee)
                .WithMany()
                .HasForeignKey(e => e.EmployeeID)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.EmployeeID);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.TableName);
        });
    }

    /// <summary>Các cột nhạy cảm: không bao giờ ghi giá trị vào Audit Log.</summary>
    private static readonly HashSet<string> SensitiveColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "PasswordHash", "RefreshToken", "RefreshTokenExpiry"
    };

    /// <summary>Các cột chỉ thay đổi khi đăng nhập / làm mới phiên.</summary>
    private static readonly HashSet<string> SessionColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        "RefreshToken", "RefreshTokenExpiry"
    };

    private static readonly System.Text.Json.JsonSerializerOptions AuditJsonOptions = new()
    {
        // Giữ nguyên tiếng Việt có dấu thay vì escape thành \uXXXX
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
    };

    /// <summary>Tự động ghi Audit Log cho mọi thay đổi được lưu vào DB.</summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var pendingAudit = ChangeTracker.Entries<MajorAuditedEntity>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        if (pendingAudit.Count == 0)
            return await base.SaveChangesAsync(cancellationToken);

        var currentUserId = AuditUserContext.CurrentUserId;
        var currentUsername = AuditUserContext.CurrentUsername;

        // Thu thập trước khi lưu (giá trị gốc chỉ còn trước SaveChanges).
        // Với bản ghi thêm mới, khóa chính chỉ có sau khi lưu nên giữ lại entry để đọc sau.
        var pending = new List<(AuditLog Log, Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<MajorAuditedEntity> Entry)>();

        foreach (var entry in pendingAudit)
        {
            var table = entry.Entity.GetType().Name;
            var action = entry.State switch
            {
                EntityState.Added => "CREATE",
                EntityState.Deleted => "DELETE",
                _ => "UPDATE"
            };

            string? oldValues = null, newValues = null, changedColumns = null;
            int? logUserId = currentUserId;
            string? logUsername = currentUsername;

            if (entry.State == EntityState.Added)
            {
                newValues = SerializeProps(entry, p => !SensitiveColumns.Contains(p.Metadata.Name), useCurrent: true);
            }
            else if (entry.State == EntityState.Deleted)
            {
                oldValues = SerializeProps(entry, p => !SensitiveColumns.Contains(p.Metadata.Name));
            }
            else
            {
                var changed = entry.Properties
                    .Where(p => !Equals(p.CurrentValue, p.OriginalValue))
                    .Select(p => p.Metadata.Name)
                    .ToList();
                if (changed.Count == 0) continue;

                if (entry.Entity is User sessionUser && changed.All(SessionColumns.Contains))
                {
                    // Chỉ làm mới token => ghi nhận là một lần đăng nhập, KHÔNG lưu giá trị token
                    action = "LOGIN";
                    logUserId = sessionUser.UserID;
                    logUsername = sessionUser.Username;
                }
                else
                {
                    var visible = changed.Where(c => !SensitiveColumns.Contains(c)).ToList();
                    changedColumns = string.Join(",", changed);
                    oldValues = SerializeProps(entry, p => visible.Contains(p.Metadata.Name));
                    newValues = SerializeProps(entry, p => visible.Contains(p.Metadata.Name), useCurrent: true);
                }
            }

            pending.Add((new AuditLog
            {
                UserID = logUserId,
                Username = logUsername,
                TableName = table,
                Action = action,
                ChangedColumns = changedColumns,
                OldValues = oldValues,
                NewValues = newValues,
                Timestamp = DateTime.Now
            }, entry));
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        if (pending.Count > 0)
        {
            foreach (var (log, entry) in pending)
            {
                // Đọc khóa chính SAU khi lưu để có ID thật của bản ghi vừa thêm
                log.RecordID = entry.Properties
                    .FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString();
            }

            AuditLogs.AddRange(pending.Select(p => p.Log));
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private static string SerializeProps(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry<MajorAuditedEntity> entry,
        Func<Microsoft.EntityFrameworkCore.ChangeTracking.PropertyEntry, bool> filter,
        bool useCurrent = false)
    {
        var dict = new Dictionary<string, object?>();
        foreach (var prop in entry.Properties.Where(filter))
        {
            var val = useCurrent ? prop.CurrentValue : prop.OriginalValue;
            dict[prop.Metadata.Name] = val is DateTime dt ? dt.ToString("yyyy-MM-dd HH:mm:ss") : val;
        }
        return System.Text.Json.JsonSerializer.Serialize(dict, AuditJsonOptions);
    }
}

/// <summary>Đánh dấu entity quan trọng cần ghi audit log đầy đủ (giá trị cũ/mới).</summary>
public interface MajorAuditedEntity
{
}

/// <summary>Context tạm thời lưu user đang thao tác (đặt từ Middleware/Controller).</summary>
public static class AuditUserContext
{
    private static readonly AsyncLocal<(int? Id, string? Name)> Current = new();

    public static int? CurrentUserId => Current.Value.Id;
    public static string? CurrentUsername => Current.Value.Name;

    public static void Set(int? userId, string? username) => Current.Value = (userId, username);
    public static void Clear() => Current.Value = (null, null);
}
