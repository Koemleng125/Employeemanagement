using System;

namespace EmployeeMNM.Models
{
    // ============================================================
    // MVC Pattern – Model Layer
    // Entity classes representing database tables
    // ============================================================

    /// <summary>User entity – maps to the Users table.</summary>
    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public User() { }
        public User(int id, string username, string role)
        {
            UserID = id;
            Username = username;
            Role = role;
        }
    }

    /// <summary>Department entity – maps to the Departments table.</summary>
    public class Department
    {
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }
        public string Description { get; set; }

        public Department() { }
        public Department(int id, string name, string desc)
        {
            DepartmentID = id;
            DepartmentName = name;
            Description = desc;
        }

        public override string ToString() => DepartmentName;
    }

    /// <summary>Position entity – maps to the Positions table.</summary>
    public class Position
    {
        public int PositionID { get; set; }
        public string PositionName { get; set; }
        public decimal BaseSalary { get; set; }

        public Position() { }
        public Position(int id, string name, decimal salary)
        {
            PositionID = id;
            PositionName = name;
            BaseSalary = salary;
        }

        public override string ToString() => PositionName;
    }

    /// <summary>Employee entity – maps to the Employees table.</summary>
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; }   // Joined from Departments
        public int PositionID { get; set; }
        public string PositionName { get; set; }   // Joined from Positions
        public decimal BaseSalary { get; set; }   // Joined from Positions
        public DateTime HireDate { get; set; }

        public Employee() { HireDate = DateTime.Now; }

        public override string ToString() => Name;
    }

    /// <summary>Salary entity – maps to the Salary table.</summary>
    public class Salary
    {
        public int SalaryID { get; set; }
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }   // Joined from Employees
        public decimal BasicSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deduction { get; set; }
        public decimal TotalSalary => BasicSalary + Bonus - Deduction;
        public int Month { get; set; }
        public int Year { get; set; }

        public Salary() { Month = DateTime.Now.Month; Year = DateTime.Now.Year; }
    }

    /// <summary>Attendance entity – maps to the Attendance table.</summary>
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }   // Joined from Employees
        public DateTime Date { get; set; }
        public string Status { get; set; }   // Present | Absent | Late

        public Attendance() { Date = DateTime.Today; Status = "Present"; }
    }

    /// <summary>Dashboard statistics snapshot.</summary>
    public class DashboardStats
    {
        public int TotalEmployees { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalPositions { get; set; }
        public int PresentToday { get; set; }
        public int AbsentToday { get; set; }
        public int LateToday { get; set; }
    }
}
