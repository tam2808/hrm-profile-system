/*
===============================================================================
ĐỀ TÀI: THIẾT KẾ VÀ XÂY DỰNG PHÂN HỆ QUẢN LÝ HỒ SƠ NHÂN SỰ
HỆ QUẢN TRỊ CSDL: SQL SERVER (T-SQL)
MÔ TẢ:
  - Script DROP/CREATE TABLE theo đúng thứ tự khóa ngoại.
  - Bao gồm dữ liệu mẫu (Seed Data) tiếng Việt thực tế.
  - Tài khoản admin mặc định: username = 'admin', mật khẩu = 'Admin@123' (BCrypt).
===============================================================================
*/

-- Bỏ comment 2 dòng dưới nếu muốn tạo mới và chọn Database riêng:
-- CREATE DATABASE HRM_DB;
-- GO
-- USE HRM_DB;
-- GO

SET NOCOUNT ON;
GO

/* ============================================================================
   PHẦN 1: DROP TABLE THEO THỨ TỰ KHÓA NGOẠI (BẢNG CON TRƯỚC, BẢNG CHA SAU)
   ============================================================================ */

IF OBJECT_ID('dbo.auditLogs', 'U') IS NOT NULL
    DROP TABLE dbo.auditLogs;
IF OBJECT_ID('dbo.hrLeaveRequests', 'U') IS NOT NULL
    DROP TABLE dbo.hrLeaveRequests;
IF OBJECT_ID('dbo.hrEmployeeSalary', 'U') IS NOT NULL
    DROP TABLE dbo.hrEmployeeSalary;
IF OBJECT_ID('dbo.hrEmployeeWorkHistory', 'U') IS NOT NULL
    DROP TABLE dbo.hrEmployeeWorkHistory;
IF OBJECT_ID('dbo.hrEmployeeEmploymentConcurrentPositions', 'U') IS NOT NULL
    DROP TABLE dbo.hrEmployeeEmploymentConcurrentPositions;
IF OBJECT_ID('dbo.hrEmployeeEmployment', 'U') IS NOT NULL
    DROP TABLE dbo.hrEmployeeEmployment;
IF OBJECT_ID('dbo.users', 'U') IS NOT NULL
    DROP TABLE dbo.users;
IF OBJECT_ID('dbo.hrEmployees', 'U') IS NOT NULL
    DROP TABLE dbo.hrEmployees;
IF OBJECT_ID('dbo.roles', 'U') IS NOT NULL
    DROP TABLE dbo.roles;
IF OBJECT_ID('dbo.hrSalaryStep', 'U') IS NOT NULL
    DROP TABLE dbo.hrSalaryStep;
IF OBJECT_ID('dbo.hrSalaryGroup', 'U') IS NOT NULL
    DROP TABLE dbo.hrSalaryGroup;
IF OBJECT_ID('dbo.hrSalaryRank', 'U') IS NOT NULL
    DROP TABLE dbo.hrSalaryRank;
IF OBJECT_ID('dbo.hrTrainingClassification', 'U') IS NOT NULL
    DROP TABLE dbo.hrTrainingClassification;
IF OBJECT_ID('dbo.[CAT.ChucVu]', 'U') IS NOT NULL
    DROP TABLE dbo.[CAT.ChucVu];
IF OBJECT_ID('dbo.[CAT.HocVi]', 'U') IS NOT NULL
    DROP TABLE dbo.[CAT.HocVi];
IF OBJECT_ID('dbo.catalogUnit', 'U') IS NOT NULL
    DROP TABLE dbo.catalogUnit;
IF OBJECT_ID('dbo.catalogUnitGroup', 'U') IS NOT NULL
    DROP TABLE dbo.catalogUnitGroup;
GO

/* ============================================================================
   PHẦN 2: CREATE TABLE THEO THỨ TỰ KHÓA NGOẠI (BẢNG CHA TRƯỚC, BẢNG CON SAU)
   ============================================================================ */

-- 1. Nhóm đơn vị
CREATE TABLE dbo.catalogUnitGroup (
    cugID INT IDENTITY(1,1) NOT NULL,
    cugName NVARCHAR(100) NOT NULL,
    cugActived BIT NOT NULL CONSTRAINT DF_catalogUnitGroup_cugActived DEFAULT (1),
    CONSTRAINT PK_catalogUnitGroup PRIMARY KEY (cugID)
);

-- 2. Đơn vị / Phòng ban / Khoa
CREATE TABLE dbo.catalogUnit (
    unitID INT IDENTITY(1,1) NOT NULL,
    unitName NVARCHAR(128) NOT NULL,
    cugID INT NOT NULL,
    isActived BIT NULL CONSTRAINT DF_catalogUnit_isActived DEFAULT (1),
    CONSTRAINT PK_catalogUnit PRIMARY KEY (unitID),
    CONSTRAINT FK_catalogUnit_catalogUnitGroup FOREIGN KEY (cugID)
        REFERENCES dbo.catalogUnitGroup(cugID)
);

-- 3. Danh mục Học vị
CREATE TABLE dbo.[CAT.HocVi] (
    HocViID INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(100) NULL,
    CONSTRAINT PK_CAT_HocVi PRIMARY KEY (HocViID)
);

-- 4. Danh mục Chức vụ
CREATE TABLE dbo.[CAT.ChucVu] (
    ChucVuId INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(128) NOT NULL,
    CONSTRAINT PK_CAT_ChucVu PRIMARY KEY (ChucVuId)
);

-- 5. Xếp loại đào tạo
CREATE TABLE dbo.hrTrainingClassification (
    trainingClassificationID INT IDENTITY(1,1) NOT NULL,
    trainingClassificationCode VARCHAR(32) NOT NULL,
    trainingClassificationName NVARCHAR(128) NOT NULL,
    isActived BIT NULL CONSTRAINT DF_hrTrainingClassification_isActived DEFAULT (1),
    CONSTRAINT PK_hrTrainingClassification PRIMARY KEY (trainingClassificationID)
);

-- 6. Ngạch lương
CREATE TABLE dbo.hrSalaryRank (
    salaryRankID INT IDENTITY(1,1) NOT NULL,
    salaryRankCode VARCHAR(32) NOT NULL,
    salaryRankName NVARCHAR(128) NOT NULL,
    isActived BIT NULL CONSTRAINT DF_hrSalaryRank_isActived DEFAULT (1),
    CONSTRAINT PK_hrSalaryRank PRIMARY KEY (salaryRankID)
);

-- 7. Nhóm lương
CREATE TABLE dbo.hrSalaryGroup (
    salaryGroupID INT IDENTITY(1,1) NOT NULL,
    salaryGroupCode VARCHAR(32) NOT NULL,
    salaryGroupName NVARCHAR(128) NOT NULL,
    isActived BIT NULL CONSTRAINT DF_hrSalaryGroup_isActived DEFAULT (1),
    CONSTRAINT PK_hrSalaryGroup PRIMARY KEY (salaryGroupID)
);

-- 8. Bậc lương
CREATE TABLE dbo.hrSalaryStep (
    salaryStepID INT IDENTITY(1,1) NOT NULL,
    salaryStepCode VARCHAR(32) NOT NULL,
    salaryStepName NVARCHAR(128) NOT NULL,
    isActived BIT NULL CONSTRAINT DF_hrSalaryStep_isActived DEFAULT (1),
    CONSTRAINT PK_hrSalaryStep PRIMARY KEY (salaryStepID)
);

-- 9. Vai trò hệ thống
CREATE TABLE dbo.roles (
    roleID INT IDENTITY(1,1) NOT NULL,
    roleCode VARCHAR(32) NOT NULL,
    roleName NVARCHAR(64) NULL,
    CONSTRAINT PK_roles PRIMARY KEY (roleID),
    CONSTRAINT UQ_roles_roleCode UNIQUE (roleCode)
);

-- 10. Hồ sơ nhân viên (Bảng trục trung tâm)
CREATE TABLE dbo.hrEmployees (
    employeeID INT IDENTITY(1,1) NOT NULL,
    employeeCode VARCHAR(32) NOT NULL,
    fullName NVARCHAR(128) NULL,
    dateOfBirth DATE NULL,
    genderID INT NULL, -- 1: Nam, 2: Nữ
    degreeID INT NULL,
    unitID INT NULL,
    positionID INT NULL,
    phone VARCHAR(20) NULL,
    email VARCHAR(128) NULL,
    isActived BIT NULL CONSTRAINT DF_hrEmployees_isActived DEFAULT (1),
    createdBy INT NULL,
    createdAt DATETIME NULL CONSTRAINT DF_hrEmployees_createdAt DEFAULT (GETDATE()),
    updatedBy INT NULL,
    updatedAt DATETIME NULL,
    deletedAt DATETIME NULL,
    CONSTRAINT PK_hrEmployees PRIMARY KEY (employeeID),
    CONSTRAINT UQ_hrEmployees_employeeCode UNIQUE (employeeCode),
    CONSTRAINT FK_hrEmployees_HocVi FOREIGN KEY (degreeID)
        REFERENCES dbo.[CAT.HocVi](HocViID),
    CONSTRAINT FK_hrEmployees_catalogUnit FOREIGN KEY (unitID)
        REFERENCES dbo.catalogUnit(unitID),
    CONSTRAINT FK_hrEmployees_ChucVu FOREIGN KEY (positionID)
        REFERENCES dbo.[CAT.ChucVu](ChucVuId)
);

-- 11. Tài khoản người dùng
CREATE TABLE dbo.users (
    userID INT IDENTITY(1,1) NOT NULL,
    username VARCHAR(64) NOT NULL,
    passwordHash VARCHAR(256) NOT NULL,
    email VARCHAR(128) NOT NULL,
    fullName NVARCHAR(128) NULL,
    roleID INT NOT NULL,
    employeeID INT NULL,
    refreshToken VARCHAR(512) NULL,
    refreshTokenExpiry DATETIME NULL,
    isActived BIT NULL CONSTRAINT DF_users_isActived DEFAULT (1),
    createdAt DATETIME NULL CONSTRAINT DF_users_createdAt DEFAULT (GETDATE()),
    CONSTRAINT PK_users PRIMARY KEY (userID),
    CONSTRAINT UQ_users_username UNIQUE (username),
    CONSTRAINT UQ_users_email UNIQUE (email),
    CONSTRAINT FK_users_roles FOREIGN KEY (roleID)
        REFERENCES dbo.roles(roleID),
    CONSTRAINT FK_users_hrEmployees FOREIGN KEY (employeeID)
        REFERENCES dbo.hrEmployees(employeeID)
);

-- 12. Thông tin bổ nhiệm / Vị trí việc làm chính
CREATE TABLE dbo.hrEmployeeEmployment (
    employmentID INT IDENTITY(1,1) NOT NULL,
    employeeID INT NOT NULL,
    positionID INT NOT NULL,
    isActived BIT NULL CONSTRAINT DF_hrEmployeeEmployment_isActived DEFAULT (1),
    CONSTRAINT PK_hrEmployeeEmployment PRIMARY KEY (employmentID),
    CONSTRAINT FK_hrEmployeeEmployment_hrEmployees FOREIGN KEY (employeeID)
        REFERENCES dbo.hrEmployees(employeeID),
    CONSTRAINT FK_hrEmployeeEmployment_ChucVu FOREIGN KEY (positionID)
        REFERENCES dbo.[CAT.ChucVu](ChucVuId)
);

-- 13. Chức vụ kiêm nhiệm
CREATE TABLE dbo.hrEmployeeEmploymentConcurrentPositions (
    employmentID INT NOT NULL,
    positionID INT NOT NULL,
    CONSTRAINT PK_hrEmployeeEmploymentConcurrentPositions PRIMARY KEY (employmentID, positionID),
    CONSTRAINT FK_hrEmpConcurrent_employment FOREIGN KEY (employmentID)
        REFERENCES dbo.hrEmployeeEmployment(employmentID),
    CONSTRAINT FK_hrEmpConcurrent_ChucVu FOREIGN KEY (positionID)
        REFERENCES dbo.[CAT.ChucVu](ChucVuId)
);

-- 14. Quá trình công tác
CREATE TABLE dbo.hrEmployeeWorkHistory (
    workHistoryID INT IDENTITY(1,1) NOT NULL,
    employeeID INT NOT NULL,
    fromDate DATETIME NOT NULL,
    toDate DATETIME NULL,
    unitName NVARCHAR(256) NOT NULL,
    positionID INT NOT NULL,
    decisionFileName NVARCHAR(256) NULL,
    decisionFilePath VARCHAR(512) NULL,
    isActived TINYINT NOT NULL CONSTRAINT DF_hrEmployeeWorkHistory_isActived DEFAULT (1),
    createdBy INT NOT NULL,
    createdAt DATETIME NULL CONSTRAINT DF_hrEmployeeWorkHistory_createdAt DEFAULT (GETDATE()),
    updatedBy INT NULL,
    updatedAt DATETIME NULL,
    deletedBy INT NULL,
    deletedAt DATETIME NULL,
    CONSTRAINT PK_hrEmployeeWorkHistory PRIMARY KEY (workHistoryID),
    CONSTRAINT FK_hrEmployeeWorkHistory_hrEmployees FOREIGN KEY (employeeID)
        REFERENCES dbo.hrEmployees(employeeID),
    CONSTRAINT FK_hrEmployeeWorkHistory_ChucVu FOREIGN KEY (positionID)
        REFERENCES dbo.[CAT.ChucVu](ChucVuId)
);

-- 15. Diễn biến lương nhân viên
CREATE TABLE dbo.hrEmployeeSalary (
    salaryID INT IDENTITY(1,1) NOT NULL,
    employeeID INT NOT NULL,
    salaryRankID INT NOT NULL,
    salaryGroupID INT NULL,
    salaryStepID INT NOT NULL,
    benefitStartDate DATETIME NOT NULL,
    isActived BIT NULL CONSTRAINT DF_hrEmployeeSalary_isActived DEFAULT (1),
    CONSTRAINT PK_hrEmployeeSalary PRIMARY KEY (salaryID),
    CONSTRAINT FK_hrEmployeeSalary_hrEmployees FOREIGN KEY (employeeID)
        REFERENCES dbo.hrEmployees(employeeID),
    CONSTRAINT FK_hrEmployeeSalary_salaryRank FOREIGN KEY (salaryRankID)
        REFERENCES dbo.hrSalaryRank(salaryRankID),
    CONSTRAINT FK_hrEmployeeSalary_salaryGroup FOREIGN KEY (salaryGroupID)
        REFERENCES dbo.hrSalaryGroup(salaryGroupID),
    CONSTRAINT FK_hrEmployeeSalary_salaryStep FOREIGN KEY (salaryStepID)
        REFERENCES dbo.hrSalaryStep(salaryStepID)
);

-- 16. Đơn nghỉ phép nhân viên
CREATE TABLE dbo.hrLeaveRequests (
    leaveID INT IDENTITY(1,1) NOT NULL,
    employeeID INT NOT NULL,
    leaveType INT NOT NULL CONSTRAINT DF_hrLeaveRequests_leaveType DEFAULT (1),
    fromDate DATE NOT NULL,
    toDate DATE NOT NULL,
    reason NVARCHAR(500) NULL,
    status INT NOT NULL CONSTRAINT DF_hrLeaveRequests_status DEFAULT (0),
    approverID INT NULL,
    approverNote NVARCHAR(500) NULL,
    approvedAt DATETIME2 NULL,
    createdBy INT NULL,
    createdAt DATETIME2 NULL CONSTRAINT DF_hrLeaveRequests_createdAt DEFAULT (GETDATE()),
    updatedBy INT NULL,
    updatedAt DATETIME2 NULL,
    CONSTRAINT PK_hrLeaveRequests PRIMARY KEY (leaveID),
    CONSTRAINT FK_hrLeaveRequests_hrEmployees FOREIGN KEY (employeeID)
        REFERENCES dbo.hrEmployees(employeeID)
);

-- 17. Nhật ký hệ thống (Audit Logs)
CREATE TABLE dbo.auditLogs (
    auditID BIGINT IDENTITY(1,1) NOT NULL,
    userID INT NULL,
    username NVARCHAR(64) NULL,
    tableName NVARCHAR(64) NOT NULL,
    recordID NVARCHAR(32) NULL,
    action NVARCHAR(16) NOT NULL,
    changedColumns NVARCHAR(256) NULL,
    oldValues NVARCHAR(MAX) NULL,
    newValues NVARCHAR(MAX) NULL,
    timestamp DATETIME2 NOT NULL CONSTRAINT DF_auditLogs_timestamp DEFAULT (GETDATE()),
    CONSTRAINT PK_auditLogs PRIMARY KEY (auditID)
);
GO

/* ============================================================================
   PHẦN 3: INSERT DỮ LIỆU MẪU (SEED DATA)
   ============================================================================ */

-- 3.1. Nhóm đơn vị
INSERT INTO dbo.catalogUnitGroup (cugName, cugActived)
VALUES
    (N'Ban Giám hiệu', 1),                 -- 1
    (N'Khối Phòng ban chức năng', 1),      -- 2
    (N'Khối Khoa chuyên môn', 1),          -- 3
    (N'Trung tâm & Viện nghiên cứu', 1);   -- 4

-- 3.2. Đơn vị trực thuộc
INSERT INTO dbo.catalogUnit (unitName, cugID, isActived)
VALUES
    (N'Ban Giám hiệu', 1, 1),                      -- 1
    (N'Phòng Tổ chức - Hành chính', 2, 1),         -- 2
    (N'Phòng Kế hoạch - Tài chính', 2, 1),         -- 3
    (N'Phòng Đào tạo', 2, 1),                      -- 4
    (N'Khoa Công nghệ thông tin', 3, 1),           -- 5
    (N'Khoa Kinh tế & Quản trị', 3, 1),            -- 6
    (N'Trung tâm Chuyển đổi số', 4, 1);            -- 7

-- 3.3. Học vị
INSERT INTO dbo.[CAT.HocVi] (Name)
VALUES
    (N'Cử nhân'),                 -- 1
    (N'Kỹ sư'),                   -- 2
    (N'Thạc sĩ'),                 -- 3
    (N'Tiến sĩ'),                 -- 4
    (N'Phó Giáo sư - Tiến sĩ');   -- 5

-- 3.4. Chức vụ
INSERT INTO dbo.[CAT.ChucVu] (Name)
VALUES
    (N'Hiệu trưởng'),             -- 1
    (N'Phó Hiệu trưởng'),         -- 2
    (N'Trưởng phòng'),            -- 3
    (N'Phó Trưởng phòng'),        -- 4
    (N'Trưởng khoa'),             -- 5
    (N'Phó Trưởng khoa'),         -- 6
    (N'Trưởng bộ môn'),           -- 7
    (N'Giảng viên chính'),        -- 8
    (N'Giảng viên'),              -- 9
    (N'Chuyên viên');             -- 10

-- 3.5. Xếp loại đào tạo
INSERT INTO dbo.hrTrainingClassification (trainingClassificationCode, trainingClassificationName, isActived)
VALUES
    ('XUAT_SAC', N'Xuất sắc', 1),
    ('KHA',      N'Khá', 1),
    ('DAT',      N'Đạt', 1);

-- 3.6. Ngạch lương
INSERT INTO dbo.hrSalaryRank (salaryRankCode, salaryRankName, isActived)
VALUES
    ('V.09.02.03', N'Giảng viên hạng III', 1), -- 1
    ('V.09.02.02', N'Giảng viên chính', 1),    -- 2
    ('01.003',     N'Chuyên viên', 1);         -- 3

-- 3.7. Nhóm lương
INSERT INTO dbo.hrSalaryGroup (salaryGroupCode, salaryGroupName, isActived)
VALUES
    ('A1',   N'Viên chức loại A1', 1),   -- 1
    ('A2.1', N'Viên chức loại A2.1', 1), -- 2
    ('A3.1', N'Viên chức loại A3.1', 1); -- 3

-- 3.8. Bậc lương
INSERT INTO dbo.hrSalaryStep (salaryStepCode, salaryStepName, isActived)
VALUES
    ('BAC_1', N'Bậc 1', 1), -- 1
    ('BAC_4', N'Bậc 4', 1), -- 2
    ('BAC_9', N'Bậc 9', 1); -- 3

-- 3.9. Vai trò
INSERT INTO dbo.roles (roleCode, roleName)
VALUES
    ('ADMIN',      N'Quản trị hệ thống'), -- 1
    ('HR_MANAGER', N'Quản lý nhân sự'),   -- 2
    ('EMPLOYEE',   N'Nhân viên');         -- 3

-- 3.10. Nhân viên (8 nhân viên mẫu thực tế)
INSERT INTO dbo.hrEmployees (
    employeeCode, fullName, dateOfBirth, genderID, degreeID, unitID, positionID,
    phone, email, isActived, createdBy
)
VALUES
    ('NV001', N'PGS.TS. Nguyễn Minh Hoàng', '1972-04-15', 1, 5, 1, 1,  '0912345001', 'hoang.nm@hrm.edu.vn',  1, 1), -- 1: Hiệu trưởng
    ('NV002', N'ThS. Trần Thị Ngọc Lan',    '1984-09-20', 2, 3, 2, 3,  '0912345002', 'lan.ttn@hrm.edu.vn',   1, 1), -- 2: Trưởng phòng TCHC
    ('NV003', N'TS. Lê Quốc Bảo',           '1979-11-08', 1, 4, 5, 5,  '0912345003', 'bao.lq@hrm.edu.vn',    1, 1), -- 3: Trưởng khoa CNTT
    ('NV004', N'ThS. Phạm Anh Tuấn',        '1990-02-14', 1, 3, 5, 9,  '0912345004', 'tuan.pa@hrm.edu.vn',   1, 1), -- 4: Giảng viên CNTT
    ('NV005', N'TS. Vũ Thị Thu Hà',         '1982-06-30', 2, 4, 6, 6,  '0912345005', 'ha.vtt@hrm.edu.vn',    1, 1), -- 5: Phó Trưởng khoa Kinh tế
    ('NV006', N'CN. Đặng Hoàng Nam',        '1993-08-12', 1, 1, 3, 10, '0912345006', 'nam.dh@hrm.edu.vn',    1, 1), -- 6: Chuyên viên KHTC
    ('NV007', N'KS. Bùi Thị Mai Anh',       '1991-12-03', 2, 2, 7, 4,  '0912345007', 'anh.btm@hrm.edu.vn',   1, 1), -- 7: Phó Trưởng phòng/TT CĐS
    ('NV008', N'ThS. Hoàng Đức Mạnh',       '1987-05-25', 1, 3, 4, 10, '0912345008', 'manh.hd@hrm.edu.vn',   1, 1); -- 8: Chuyên viên Đào tạo

-- 3.11. Tài khoản đăng nhập
-- Hash BCrypt bên dưới tương ứng mật khẩu gốc: Admin@123
INSERT INTO dbo.users (
    username, passwordHash, email, fullName, roleID, employeeID, isActived
)
VALUES
    ('admin',   '$2a$11$iTyofcUGFjU74dJeElQZUOrUMP0gIycRkSOlx91pi5mXTQAuxShmW', 'admin@hrm.edu.vn',   N'Quản trị viên hệ thống',   1, NULL, 1),
    ('hr.lan',  '$2a$11$iTyofcUGFjU74dJeElQZUOrUMP0gIycRkSOlx91pi5mXTQAuxShmW', 'lan.ttn@hrm.edu.vn', N'Trần Thị Ngọc Lan',        2, 2,    1),
    ('nv.tuan', '$2a$11$iTyofcUGFjU74dJeElQZUOrUMP0gIycRkSOlx91pi5mXTQAuxShmW', 'tuan.pa@hrm.edu.vn', N'Phạm Anh Tuấn',            3, 4,    1);

-- 3.12. Vị trí việc làm chính (hrEmployeeEmployment)
INSERT INTO dbo.hrEmployeeEmployment (employeeID, positionID, isActived)
VALUES
    (1, 1,  1), -- employmentID = 1 (NV001 - Hiệu trưởng)
    (2, 3,  1), -- employmentID = 2 (NV002 - Trưởng phòng)
    (3, 5,  1), -- employmentID = 3 (NV003 - Trưởng khoa)
    (4, 9,  1), -- employmentID = 4 (NV004 - Giảng viên)
    (5, 6,  1), -- employmentID = 5 (NV005 - Phó Trưởng khoa)
    (6, 10, 1), -- employmentID = 6 (NV006 - Chuyên viên)
    (7, 4,  1), -- employmentID = 7 (NV007 - Phó Trưởng phòng)
    (8, 10, 1); -- employmentID = 8 (NV008 - Chuyên viên)

-- 3.13. Chức vụ kiêm nhiệm (hrEmployeeEmploymentConcurrentPositions)
INSERT INTO dbo.hrEmployeeEmploymentConcurrentPositions (employmentID, positionID)
VALUES
    (1, 8),  -- Hiệu trưởng kiêm Giảng viên chính
    (2, 10), -- Trưởng phòng TCHC kiêm Chuyên viên
    (3, 8),  -- Trưởng khoa CNTT kiêm Giảng viên chính
    (5, 7),  -- Phó Trưởng khoa Kinh tế kiêm Trưởng bộ môn
    (7, 10); -- Phó Trưởng phòng TT CĐS kiêm Chuyên viên

-- 3.14. Quá trình công tác (hrEmployeeWorkHistory)
INSERT INTO dbo.hrEmployeeWorkHistory (
    employeeID, fromDate, toDate, unitName, positionID,
    decisionFileName, decisionFilePath, isActived, createdBy
)
VALUES
    (1, '2010-09-01', '2018-08-31', N'Khoa Công nghệ thông tin',         5, N'QD_BoNhiem_TruongKhoa_NV001.pdf',  '/uploads/decisions/qd_001_2010.pdf', 1, 1),
    (1, '2018-09-01', NULL,         N'Ban Giám hiệu',                     1, N'QD_BoNhiem_HieuTruong_NV001.pdf', '/uploads/decisions/qd_001_2018.pdf', 1, 1),

    (2, '2012-03-01', '2019-05-31', N'Phòng Tổ chức - Hành chính',        10, N'QD_TuyenDung_NV002.pdf',         '/uploads/decisions/qd_002_2012.pdf', 1, 1),
    (2, '2019-06-01', NULL,         N'Phòng Tổ chức - Hành chính',        3, N'QD_BoNhiem_TruongPhong_NV002.pdf','/uploads/decisions/qd_002_2019.pdf', 1, 1),

    (3, '2014-01-15', '2020-12-31', N'Khoa Công nghệ thông tin',          8, N'QD_GiangVienChinh_NV003.pdf',    '/uploads/decisions/qd_003_2014.pdf', 1, 1),
    (3, '2021-01-01', NULL,         N'Khoa Công nghệ thông tin',          5, N'QD_BoNhiem_TruongKhoa_NV003.pdf', '/uploads/decisions/qd_003_2021.pdf', 1, 1),

    (4, '2017-09-01', NULL,         N'Khoa Công nghệ thông tin',          9, N'QD_TuyenDung_NV004.pdf',         '/uploads/decisions/qd_004_2017.pdf', 1, 1),

    (5, '2015-08-01', '2022-07-31', N'Khoa Kinh tế & Quản trị',           8, N'QD_BoNhiem_GVC_NV005.pdf',       '/uploads/decisions/qd_005_2015.pdf', 1, 1),
    (5, '2022-08-01', NULL,         N'Khoa Kinh tế & Quản trị',           6, N'QD_BoNhiem_PhoKhoa_NV005.pdf',   '/uploads/decisions/qd_005_2022.pdf', 1, 1),

    (6, '2020-04-01', NULL,         N'Phòng Kế hoạch - Tài chính',        10, N'QD_TuyenDung_NV006.pdf',         '/uploads/decisions/qd_006_2020.pdf', 1, 1),
    (7, '2019-10-01', NULL,         N'Trung tâm Chuyển đổi số',           4, N'QD_BoNhiem_PhoPhong_NV007.pdf',  '/uploads/decisions/qd_007_2019.pdf', 1, 1),
    (8, '2018-06-15', NULL,         N'Phòng Đào tạo',                     10, N'QD_TuyenDung_NV008.pdf',         '/uploads/decisions/qd_008_2018.pdf', 1, 1);

-- 3.15. Lương nhân viên (hrEmployeeSalary)
INSERT INTO dbo.hrEmployeeSalary (
    employeeID, salaryRankID, salaryGroupID, salaryStepID, benefitStartDate, isActived
)
VALUES
    (1, 2, 3, 3, '2023-01-01', 1), -- NV001: Giảng viên chính | A3.1 | Bậc 9
    (2, 3, 2, 2, '2022-06-01', 1), -- NV002: Chuyên viên      | A2.1 | Bậc 4
    (3, 2, 2, 2, '2023-03-01', 1), -- NV003: Giảng viên chính | A2.1 | Bậc 4
    (4, 1, 1, 1, '2021-09-01', 1), -- NV004: Giảng viên III   | A1   | Bậc 1
    (5, 2, 2, 2, '2022-08-01', 1), -- NV005: Giảng viên chính | A2.1 | Bậc 4
    (6, 3, 1, 1, '2023-04-01', 1), -- NV006: Chuyên viên      | A1   | Bậc 1
    (7, 3, 2, 2, '2024-01-01', 1), -- NV007: Chuyên viên      | A2.1 | Bậc 4
    (8, 3, 1, 2, '2022-07-01', 1); -- NV008: Chuyên viên      | A1   | Bậc 4

-- 3.16. Đơn nghỉ phép mẫu (hrLeaveRequests)
INSERT INTO dbo.hrLeaveRequests (
    employeeID, leaveType, fromDate, toDate, reason, status, approverID, approverNote, approvedAt, createdBy
)
VALUES
    (4, 1, '2026-12-22', '2026-12-24', N'Nghỉ phép năm giải quyết việc gia đình', 1, 1, N'Đồng ý phê duyệt', GETDATE(), 3),
    (6, 2, '2026-12-25', '2026-12-26', N'Nghỉ ốm khám sức khỏe định kỳ',           0, NULL, NULL,            NULL,      1),
    (7, 1, '2027-01-05', '2027-01-07', N'Nghỉ phép năm kết hợp công việc cá nhân', 0, NULL, NULL,            NULL,      1);
GO
