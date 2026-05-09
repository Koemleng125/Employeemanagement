# Employee Management System
### C# Windows Forms + SQL Server | 3-Layer Architecture | 5 Design Patterns

---

## Overview

A complete desktop Employee Management System built with:
- **Language:** C# (.NET Framework 4.8)
- **UI:** Windows Forms
- **Database:** SQL Server
- **Architecture:** 3-Layer (Presentation → BLL → DAL)
- **Design Patterns:** Singleton, Factory, Repository, MVC, Observer

---

##  Project Structure

```
EmployeeManagementSystem/
│
├── Program.cs                     ← Application entry point
│
├── Models/
│   └── Models.cs                  ← Entity classes (MVC Model)
│
├── DAL/  (Data Access Layer)
│   ├── DatabaseConnection.cs      ← Singleton Pattern
│   ├── EntityFactory.cs           ← Factory Pattern
│   └── Repositories.cs            ← Repository Pattern (CRUD)
│
├── BLL/  (Business Logic Layer)
│   └── Services.cs                ← Validation + business rules
│
├── Observers/
│   └── DataChangeNotifier.cs      ← Observer Pattern
│
├── Utils/
│   └── SessionManager.cs          ← Session/login state
│
├── Forms/  (Presentation Layer / MVC View)
│   ├── LoginForm.cs
│   ├── DashboardForm.cs           ← Implements IDataObserver
│   ├── EmployeeForm.cs
│   └── OtherForms.cs              ← Department, Position, Salary, Attendance
│
└── Database/
    └── DatabaseSetup.sql          ← Full DB script (tables + stored procedures)
```

---

## Design Patterns Applied

### 1. Singleton Pattern (`DatabaseConnection.cs`)
- Only **one** `DatabaseConnection` instance exists throughout the application.
- Thread-safe using double-checked locking.
- All repositories share the same connection factory.

```csharp
// Usage
SqlConnection conn = DatabaseConnection.Instance.GetConnection();
```

### 2. Factory Pattern (`EntityFactory.cs`)
- `DefaultEntityFactory` centralises creation of all entity objects.
- Shields callers from constructors and applies default values.

```csharp
// Usage
var emp = DefaultEntityFactory.Instance.CreateEmployee(
    name, gender, phone, address, deptId, posId, hireDate);
```

### 3. Repository Pattern (`Repositories.cs`)
- Each entity has its own repository: `EmployeeRepository`, `DepartmentRepository`, etc.
- All CRUD operations are encapsulated; stored procedures are used exclusively.
- BLL calls repositories; no SQL in BLL or forms.

### 4. MVC Pattern
| Layer      | Role                               |
|------------|------------------------------------|
| **Model**  | `Models/Models.cs` – entity classes |
| **View**   | `Forms/*.cs` – Windows Forms UI    |
| **Controller** | `BLL/Services.cs` – logic between UI and DAL |

### 5. Observer Pattern (`DataChangeNotifier.cs`)
- `DashboardForm` implements `IDataObserver` and registers with `DataChangeNotifier`.
- Whenever employee, attendance, salary, or department data changes, the Dashboard **automatically** refreshes its statistics.

```csharp
// Dashboard registers on load
DataChangeNotifier.Instance.RegisterObserver(this);

// Services publish after each change
_notifier.NotifyObservers(DataChangeType.EmployeeAdded, "Employee added.");
```

---

## Setup Instructions

### Step 1 – Prerequisites
- Visual Studio 2019 or later (Community edition is fine)
- SQL Server 2016+ or SQL Server Express
- .NET Framework 4.8

### Step 2 – Create the Database
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your SQL Server instance
3. Open `Database/DatabaseSetup.sql`
4. Click **Execute (F5)**

This creates:
- Database `EmployeeManagementDB`
- All 6 tables (Users, Departments, Positions, Employees, Salary, Attendance)
- All stored procedures
- Sample seed data

### Step 3 – Configure Connection String
Open `DAL/DatabaseConnection.cs` and update the connection string:

```csharp
// Windows Authentication (default)
private const string ConnectionString =
    "Server=.;Database=EmployeeManagementDB;Integrated Security=True;";

// OR SQL Server Authentication
private const string ConnectionString =
    "Server=YOUR_SERVER;Database=EmployeeManagementDB;User Id=sa;Password=YourPassword;";
```

Common server name examples:
| Instance          | Server value        |
|-------------------|---------------------|
| Default local     | `.` or `localhost`  |
| SQL Express       | `.\SQLEXPRESS`      |
| Named instance    | `SERVER\INSTANCE`   |

### Step 4 – Open in Visual Studio
1. Open `EmployeeManagementSystem.csproj` in Visual Studio
2. Build → Build Solution (Ctrl+Shift+B)
3. Run (F5)

### Step 5 – Login
Use the default credentials:
| Username  | Password    | Role    |
|-----------|-------------|---------|
| `admin`   | `admin123`  | Admin   |
| `manager` | `manager123`| Manager |

---

##  Forms & Features

### Login Form
- Username & password authentication
- Password show/hide toggle
- Enter key support
- Error feedback

### Dashboard
- Live stat cards: Total Employees, Departments, Positions
- Today's attendance summary (Present / Absent / Late)
- **Auto-refreshes** via Observer Pattern when data changes
- Navigation sidebar + quick-action buttons
- Session display (logged-in user & role)

### Employee Management
- Add / Update / Delete employees
- Search by name, phone, or department
- DataGridView with colour-coded alternate rows
- Full form with dropdowns for Department & Position

### Department Management
- Add / Update / Delete departments
- Prevents deletion if employees are assigned

### Position Management
- Add / Update / Delete positions with base salary
- Prevents deletion if employees are assigned

### Salary Management
- Record monthly salary per employee
- **Auto-calculates:** `Total = Basic + Bonus - Deduction`
- Prevents duplicate entries for same employee + month + year
- Color-coded total salary field

### Attendance Management
- Record daily attendance: **Present / Absent / Late**
- Filter records by date
- Color-coded status display
- Prevents duplicate attendance on same date

---

## Database Tables

```sql
Users        (UserID, Username, Password, Role)
Departments  (DepartmentID, DepartmentName, Description)
Positions    (PositionID, PositionName, BaseSalary)
Employees    (EmployeeID, Name, Gender, Phone, Address, DepartmentID, PositionID, HireDate)
Salary       (SalaryID, EmployeeID, BasicSalary, Bonus, Deduction, TotalSalary[computed], Month, Year)
Attendance   (AttendanceID, EmployeeID, Date, Status)
```

---

## Business Rules

- Department / Position cannot be deleted if employees are assigned
- Salary record is unique per employee per month/year
- Attendance is unique per employee per date
- All salary values must be non-negative
- Employee name, gender, department, and position are required fields

---

## Technologies

| Component  | Technology                     |
|------------|-------------------------------|
| Language   | C# 7.3+                       |
| Framework  | .NET Framework 4.8            |
| UI         | Windows Forms (WinForms)      |
| Database   | SQL Server                    |
| Data Access| ADO.NET (SqlConnection, SqlCommand) |
| Queries    | Stored Procedures only        |

---

## Extending the System

To add a new module (e.g., Leave Management):
1. Add table + stored procedures to `DatabaseSetup.sql`
2. Create `Leave` model in `Models.cs`
3. Add `LeaveRepository` in `Repositories.cs`
4. Add `LeaveService` in `Services.cs`
5. Create `LeaveForm.cs` in Forms/
6. Add navigation button in `DashboardForm.cs`
7. Add `DataChangeType.LeaveChanged` to the Observer enum

---

*Employee Management System v1.0 — Built with C# Windows Forms*
