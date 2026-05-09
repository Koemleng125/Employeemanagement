USE EmployeeManagementDB;
GO

-- Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID      INT IDENTITY(1,1) PRIMARY KEY,
        Username    NVARCHAR(50)  NOT NULL UNIQUE,
        Password    NVARCHAR(255) NOT NULL,
        Role        NVARCHAR(20)  NOT NULL DEFAULT 'Employee' -- Admin, Manager, Employee
    );
    PRINT 'Table Users created.';
END
GO

-- Departments Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Departments')
BEGIN
    CREATE TABLE Departments (
        DepartmentID   INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL UNIQUE,
        Description    NVARCHAR(255)
    );
    PRINT 'Table Departments created.';
END
GO

-- Positions Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Positions')
BEGIN
    CREATE TABLE Positions (
        PositionID   INT IDENTITY(1,1) PRIMARY KEY,
        PositionName NVARCHAR(100) NOT NULL UNIQUE,
        BaseSalary   DECIMAL(18,2) NOT NULL DEFAULT 0
    );
    PRINT 'Table Positions created.';
END
GO

-- Employees Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
BEGIN
    CREATE TABLE Employees (
        EmployeeID   INT IDENTITY(1,1) PRIMARY KEY,
        Name         NVARCHAR(100) NOT NULL,
        Gender       NVARCHAR(10)  NOT NULL,
        Phone        NVARCHAR(20),
        Address      NVARCHAR(255),
        DepartmentID INT FOREIGN KEY REFERENCES Departments(DepartmentID),
        PositionID   INT FOREIGN KEY REFERENCES Positions(PositionID),
        HireDate     DATE NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Table Employees created.';
END
GO

-- Salary Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Salary')
BEGIN
    CREATE TABLE Salary (
        SalaryID     INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID   INT NOT NULL FOREIGN KEY REFERENCES Employees(EmployeeID) ON DELETE CASCADE,
        BasicSalary  DECIMAL(18,2) NOT NULL DEFAULT 0,
        Bonus        DECIMAL(18,2) NOT NULL DEFAULT 0,
        Deduction    DECIMAL(18,2) NOT NULL DEFAULT 0,
        TotalSalary  AS (BasicSalary + Bonus - Deduction) PERSISTED,
        Month        INT NOT NULL,
        Year         INT NOT NULL
    );
    PRINT 'Table Salary created.';
END
GO

-- Attendance Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Attendance')
BEGIN
    CREATE TABLE Attendance (
        AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeID   INT NOT NULL FOREIGN KEY REFERENCES Employees(EmployeeID) ON DELETE CASCADE,
        Date         DATE NOT NULL DEFAULT GETDATE(),
        Status       NVARCHAR(10) NOT NULL DEFAULT 'Present' -- Present, Absent, Late
    );
    PRINT 'Table Attendance created.';
END
GO

-- ============================================================
-- SEED DATA
-- ============================================================

-- Insert default admin user (password: admin123)
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, Password, Role) VALUES ('admin', 'admin123', 'Admin');
    INSERT INTO Users (Username, Password, Role) VALUES ('manager', 'manager123', 'Manager');
    PRINT 'Default users inserted.';
END
GO

-- Insert sample departments
IF NOT EXISTS (SELECT * FROM Departments WHERE DepartmentName = 'Human Resources')
BEGIN
    INSERT INTO Departments (DepartmentName, Description) VALUES
        ('Human Resources', 'Manages employee relations and recruitment'),
        ('Information Technology', 'Handles IT infrastructure and software development'),
        ('Finance', 'Manages company finances and accounting'),
        ('Marketing', 'Handles marketing campaigns and brand management'),
        ('Operations', 'Oversees day-to-day business operations');
    PRINT 'Sample departments inserted.';
END
GO

-- Insert sample positions
IF NOT EXISTS (SELECT * FROM Positions WHERE PositionName = 'Software Engineer')
BEGIN
    INSERT INTO Positions (PositionName, BaseSalary) VALUES
        ('Software Engineer', 5000.00),
        ('Senior Software Engineer', 8000.00),
        ('HR Manager', 6000.00),
        ('HR Specialist', 4000.00),
        ('Finance Manager', 7000.00),
        ('Accountant', 4500.00),
        ('Marketing Manager', 6500.00),
        ('Marketing Specialist', 4000.00),
        ('Operations Manager', 7000.00),
        ('Team Lead', 6000.00);
    PRINT 'Sample positions inserted.';
END
GO

-- ============================================================
-- STORED PROCEDURES - USERS
-- ============================================================

-- Validate Login
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ValidateUser')
    DROP PROCEDURE sp_ValidateUser;
GO
CREATE PROCEDURE sp_ValidateUser
    @Username NVARCHAR(50),
    @Password NVARCHAR(255)
AS
BEGIN
    SELECT UserID, Username, Role
    FROM Users
    WHERE Username = @Username AND Password = @Password;
END
GO

-- ============================================================
-- STORED PROCEDURES - DEPARTMENTS
-- ============================================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllDepartments')
    DROP PROCEDURE sp_GetAllDepartments;
GO
CREATE PROCEDURE sp_GetAllDepartments
AS
BEGIN
    SELECT DepartmentID, DepartmentName, Description FROM Departments ORDER BY DepartmentName;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetDepartmentByID')
    DROP PROCEDURE sp_GetDepartmentByID;
GO
CREATE PROCEDURE sp_GetDepartmentByID
    @DepartmentID INT
AS
BEGIN
    SELECT DepartmentID, DepartmentName, Description FROM Departments WHERE DepartmentID = @DepartmentID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertDepartment')
    DROP PROCEDURE sp_InsertDepartment;
GO
CREATE PROCEDURE sp_InsertDepartment
    @DepartmentName NVARCHAR(100),
    @Description    NVARCHAR(255)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Departments WHERE DepartmentName = @DepartmentName)
    BEGIN
        RAISERROR('Department name already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO Departments (DepartmentName, Description) VALUES (@DepartmentName, @Description);
    SELECT SCOPE_IDENTITY() AS NewID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateDepartment')
    DROP PROCEDURE sp_UpdateDepartment;
GO
CREATE PROCEDURE sp_UpdateDepartment
    @DepartmentID   INT,
    @DepartmentName NVARCHAR(100),
    @Description    NVARCHAR(255)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Departments WHERE DepartmentName = @DepartmentName AND DepartmentID <> @DepartmentID)
    BEGIN
        RAISERROR('Department name already exists.', 16, 1);
        RETURN;
    END
    UPDATE Departments SET DepartmentName = @DepartmentName, Description = @Description
    WHERE DepartmentID = @DepartmentID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteDepartment')
    DROP PROCEDURE sp_DeleteDepartment;
GO
CREATE PROCEDURE sp_DeleteDepartment
    @DepartmentID INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Employees WHERE DepartmentID = @DepartmentID)
    BEGIN
        RAISERROR('Cannot delete department: employees are assigned to it.', 16, 1);
        RETURN;
    END
    DELETE FROM Departments WHERE DepartmentID = @DepartmentID;
END
GO

-- ============================================================
-- STORED PROCEDURES - POSITIONS
-- ============================================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllPositions')
    DROP PROCEDURE sp_GetAllPositions;
GO
CREATE PROCEDURE sp_GetAllPositions
AS
BEGIN
    SELECT PositionID, PositionName, BaseSalary FROM Positions ORDER BY PositionName;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertPosition')
    DROP PROCEDURE sp_InsertPosition;
GO
CREATE PROCEDURE sp_InsertPosition
    @PositionName NVARCHAR(100),
    @BaseSalary   DECIMAL(18,2)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Positions WHERE PositionName = @PositionName)
    BEGIN
        RAISERROR('Position name already exists.', 16, 1);
        RETURN;
    END
    INSERT INTO Positions (PositionName, BaseSalary) VALUES (@PositionName, @BaseSalary);
    SELECT SCOPE_IDENTITY() AS NewID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdatePosition')
    DROP PROCEDURE sp_UpdatePosition;
GO
CREATE PROCEDURE sp_UpdatePosition
    @PositionID   INT,
    @PositionName NVARCHAR(100),
    @BaseSalary   DECIMAL(18,2)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Positions WHERE PositionName = @PositionName AND PositionID <> @PositionID)
    BEGIN
        RAISERROR('Position name already exists.', 16, 1);
        RETURN;
    END
    UPDATE Positions SET PositionName = @PositionName, BaseSalary = @BaseSalary
    WHERE PositionID = @PositionID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeletePosition')
    DROP PROCEDURE sp_DeletePosition;
GO
CREATE PROCEDURE sp_DeletePosition
    @PositionID INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Employees WHERE PositionID = @PositionID)
    BEGIN
        RAISERROR('Cannot delete position: employees are assigned to it.', 16, 1);
        RETURN;
    END
    DELETE FROM Positions WHERE PositionID = @PositionID;
END
GO

-- ============================================================
-- STORED PROCEDURES - EMPLOYEES
-- ============================================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllEmployees')
    DROP PROCEDURE sp_GetAllEmployees;
GO
CREATE PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SELECT e.EmployeeID, e.Name, e.Gender, e.Phone, e.Address,
           e.DepartmentID, d.DepartmentName,
           e.PositionID,  p.PositionName, p.BaseSalary,
           e.HireDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID
    LEFT JOIN Positions   p ON e.PositionID   = p.PositionID
    ORDER BY e.Name;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_SearchEmployees')
    DROP PROCEDURE sp_SearchEmployees;
GO
CREATE PROCEDURE sp_SearchEmployees
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT e.EmployeeID, e.Name, e.Gender, e.Phone, e.Address,
           e.DepartmentID, d.DepartmentName,
           e.PositionID,  p.PositionName, p.BaseSalary,
           e.HireDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentID = d.DepartmentID
    LEFT JOIN Positions   p ON e.PositionID   = p.PositionID
    WHERE e.Name LIKE '%' + @Keyword + '%'
       OR e.Phone LIKE '%' + @Keyword + '%'
       OR d.DepartmentName LIKE '%' + @Keyword + '%'
    ORDER BY e.Name;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertEmployee')
    DROP PROCEDURE sp_InsertEmployee;
GO
CREATE PROCEDURE sp_InsertEmployee
    @Name         NVARCHAR(100),
    @Gender       NVARCHAR(10),
    @Phone        NVARCHAR(20),
    @Address      NVARCHAR(255),
    @DepartmentID INT,
    @PositionID   INT,
    @HireDate     DATE
AS
BEGIN
    INSERT INTO Employees (Name, Gender, Phone, Address, DepartmentID, PositionID, HireDate)
    VALUES (@Name, @Gender, @Phone, @Address, @DepartmentID, @PositionID, @HireDate);
    SELECT SCOPE_IDENTITY() AS NewID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateEmployee')
    DROP PROCEDURE sp_UpdateEmployee;
GO
CREATE PROCEDURE sp_UpdateEmployee
    @EmployeeID   INT,
    @Name         NVARCHAR(100),
    @Gender       NVARCHAR(10),
    @Phone        NVARCHAR(20),
    @Address      NVARCHAR(255),
    @DepartmentID INT,
    @PositionID   INT,
    @HireDate     DATE
AS
BEGIN
    UPDATE Employees
    SET Name = @Name, Gender = @Gender, Phone = @Phone, Address = @Address,
        DepartmentID = @DepartmentID, PositionID = @PositionID, HireDate = @HireDate
    WHERE EmployeeID = @EmployeeID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteEmployee')
    DROP PROCEDURE sp_DeleteEmployee;
GO
CREATE PROCEDURE sp_DeleteEmployee
    @EmployeeID INT
AS
BEGIN
    DELETE FROM Employees WHERE EmployeeID = @EmployeeID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTotalEmployees')
    DROP PROCEDURE sp_GetTotalEmployees;
GO
CREATE PROCEDURE sp_GetTotalEmployees
AS
BEGIN
    SELECT COUNT(*) AS TotalEmployees FROM Employees;
END
GO

-- ============================================================
-- STORED PROCEDURES - SALARY
-- ============================================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllSalaries')
    DROP PROCEDURE sp_GetAllSalaries;
GO
CREATE PROCEDURE sp_GetAllSalaries
AS
BEGIN
    SELECT s.SalaryID, s.EmployeeID, e.Name AS EmployeeName,
           s.BasicSalary, s.Bonus, s.Deduction, s.TotalSalary, s.Month, s.Year
    FROM Salary s
    JOIN Employees e ON s.EmployeeID = e.EmployeeID
    ORDER BY s.Year DESC, s.Month DESC, e.Name;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetSalaryByEmployee')
    DROP PROCEDURE sp_GetSalaryByEmployee;
GO
CREATE PROCEDURE sp_GetSalaryByEmployee
    @EmployeeID INT
AS
BEGIN
    SELECT s.SalaryID, s.EmployeeID, e.Name AS EmployeeName,
           s.BasicSalary, s.Bonus, s.Deduction, s.TotalSalary, s.Month, s.Year
    FROM Salary s
    JOIN Employees e ON s.EmployeeID = e.EmployeeID
    WHERE s.EmployeeID = @EmployeeID
    ORDER BY s.Year DESC, s.Month DESC;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertSalary')
    DROP PROCEDURE sp_InsertSalary;
GO
CREATE PROCEDURE sp_InsertSalary
    @EmployeeID  INT,
    @BasicSalary DECIMAL(18,2),
    @Bonus       DECIMAL(18,2),
    @Deduction   DECIMAL(18,2),
    @Month       INT,
    @Year        INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Salary WHERE EmployeeID = @EmployeeID AND Month = @Month AND Year = @Year)
    BEGIN
        RAISERROR('Salary record already exists for this employee in the selected month/year.', 16, 1);
        RETURN;
    END
    INSERT INTO Salary (EmployeeID, BasicSalary, Bonus, Deduction, Month, Year)
    VALUES (@EmployeeID, @BasicSalary, @Bonus, @Deduction, @Month, @Year);
    SELECT SCOPE_IDENTITY() AS NewID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateSalary')
    DROP PROCEDURE sp_UpdateSalary;
GO
CREATE PROCEDURE sp_UpdateSalary
    @SalaryID    INT,
    @BasicSalary DECIMAL(18,2),
    @Bonus       DECIMAL(18,2),
    @Deduction   DECIMAL(18,2)
AS
BEGIN
    UPDATE Salary SET BasicSalary = @BasicSalary, Bonus = @Bonus, Deduction = @Deduction
    WHERE SalaryID = @SalaryID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteSalary')
    DROP PROCEDURE sp_DeleteSalary;
GO
CREATE PROCEDURE sp_DeleteSalary
    @SalaryID INT
AS
BEGIN
    DELETE FROM Salary WHERE SalaryID = @SalaryID;
END
GO

-- ============================================================
-- STORED PROCEDURES - ATTENDANCE
-- ============================================================

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllAttendance')
    DROP PROCEDURE sp_GetAllAttendance;
GO
CREATE PROCEDURE sp_GetAllAttendance
AS
BEGIN
    SELECT a.AttendanceID, a.EmployeeID, e.Name AS EmployeeName,
           a.Date, a.Status
    FROM Attendance a
    JOIN Employees e ON a.EmployeeID = e.EmployeeID
    ORDER BY a.Date DESC, e.Name;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAttendanceByDate')
    DROP PROCEDURE sp_GetAttendanceByDate;
GO
CREATE PROCEDURE sp_GetAttendanceByDate
    @Date DATE
AS
BEGIN
    SELECT a.AttendanceID, a.EmployeeID, e.Name AS EmployeeName,
           a.Date, a.Status
    FROM Attendance a
    JOIN Employees e ON a.EmployeeID = e.EmployeeID
    WHERE a.Date = @Date
    ORDER BY e.Name;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_InsertAttendance')
    DROP PROCEDURE sp_InsertAttendance;
GO
CREATE PROCEDURE sp_InsertAttendance
    @EmployeeID INT,
    @Date       DATE,
    @Status     NVARCHAR(10)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Attendance WHERE EmployeeID = @EmployeeID AND Date = @Date)
    BEGIN
        RAISERROR('Attendance already recorded for this employee on this date.', 16, 1);
        RETURN;
    END
    INSERT INTO Attendance (EmployeeID, Date, Status) VALUES (@EmployeeID, @Date, @Status);
    SELECT SCOPE_IDENTITY() AS NewID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateAttendance')
    DROP PROCEDURE sp_UpdateAttendance;
GO
CREATE PROCEDURE sp_UpdateAttendance
    @AttendanceID INT,
    @Status       NVARCHAR(10)
AS
BEGIN
    UPDATE Attendance SET Status = @Status WHERE AttendanceID = @AttendanceID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteAttendance')
    DROP PROCEDURE sp_DeleteAttendance;
GO
CREATE PROCEDURE sp_DeleteAttendance
    @AttendanceID INT
AS
BEGIN
    DELETE FROM Attendance WHERE AttendanceID = @AttendanceID;
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAttendanceSummaryToday')
    DROP PROCEDURE sp_GetAttendanceSummaryToday;
GO
CREATE PROCEDURE sp_GetAttendanceSummaryToday
AS
BEGIN
    SELECT
        SUM(CASE WHEN Status = 'Present' THEN 1 ELSE 0 END) AS PresentCount,
        SUM(CASE WHEN Status = 'Absent'  THEN 1 ELSE 0 END) AS AbsentCount,
        SUM(CASE WHEN Status = 'Late'    THEN 1 ELSE 0 END) AS LateCount
    FROM Attendance
    WHERE Date = CAST(GETDATE() AS DATE);
END
GO

IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetDashboardStats')
    DROP PROCEDURE sp_GetDashboardStats;
GO
CREATE PROCEDURE sp_GetDashboardStats
AS
BEGIN
    SELECT
        (SELECT COUNT(*) FROM Employees)   AS TotalEmployees,
        (SELECT COUNT(*) FROM Departments) AS TotalDepartments,
        (SELECT COUNT(*) FROM Positions)   AS TotalPositions,
        (SELECT COUNT(*) FROM Attendance WHERE Date = CAST(GETDATE() AS DATE) AND Status = 'Present') AS PresentToday,
        (SELECT COUNT(*) FROM Attendance WHERE Date = CAST(GETDATE() AS DATE) AND Status = 'Absent')  AS AbsentToday,
        (SELECT COUNT(*) FROM Attendance WHERE Date = CAST(GETDATE() AS DATE) AND Status = 'Late')    AS LateToday;
END
GO

PRINT '============================================================';
PRINT 'Database setup complete! All tables and stored procedures created.';
PRINT 'Default credentials: admin / admin123';
PRINT '============================================================';
