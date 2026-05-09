using System;
using EmployeeMNM.Models;

namespace EmployeeMNM.DAL
{
    // ============================================================
    // Factory Pattern
    // Centralises object creation – shields callers from constructors.
    // ============================================================

    /// <summary>
    /// Abstract base factory – defines the creation contract.
    /// </summary>
    public abstract class EntityFactory
    {
        public abstract Employee CreateEmployee();
        public abstract Department CreateDepartment();
        public abstract Position CreatePosition();
        public abstract Salary CreateSalary();
        public abstract Attendance CreateAttendance();
    }

    /// <summary>
    /// Concrete factory – creates default entity instances.
    /// </summary>
    public class DefaultEntityFactory : EntityFactory
    {
        // Thread-safe singleton instance of the factory itself
        private static DefaultEntityFactory _instance;
        private static readonly object _factoryLock = new object();

        private DefaultEntityFactory() { }

        public static DefaultEntityFactory Instance
        {
            get
            {
                if (_instance == null)
                    lock (_factoryLock)
                        if (_instance == null)
                            _instance = new DefaultEntityFactory();
                return _instance;
            }
        }

        public override Employee CreateEmployee()
        {
            return new Employee
            {
                Gender = "Male",
                HireDate = DateTime.Today
            };
        }

        public override Department CreateDepartment()
        {
            return new Department
            {
                Description = string.Empty
            };
        }

        public override Position CreatePosition()
        {
            return new Position
            {
                BaseSalary = 0m
            };
        }

        public override Salary CreateSalary()
        {
            return new Salary
            {
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year
            };
        }

        public override Attendance CreateAttendance()
        {
            return new Attendance
            {
                Date = DateTime.Today,
                Status = "Present"
            };
        }

        // ── Overloads with initial values ────────────────────────────────────

        public Employee CreateEmployee(string name, string gender, string phone,
                                       string address, int deptId, int posId, DateTime hireDate)
        {
            return new Employee
            {
                Name = name,
                Gender = gender,
                Phone = phone,
                Address = address,
                DepartmentID = deptId,
                PositionID = posId,
                HireDate = hireDate
            };
        }

        public Department CreateDepartment(string name, string description)
        {
            return new Department { DepartmentName = name, Description = description };
        }

        public Position CreatePosition(string name, decimal baseSalary)
        {
            return new Position { PositionName = name, BaseSalary = baseSalary };
        }

        public Salary CreateSalary(int employeeId, decimal basic, decimal bonus,
                                   decimal deduction, int month, int year)
        {
            return new Salary
            {
                EmployeeID = employeeId,
                BasicSalary = basic,
                Bonus = bonus,
                Deduction = deduction,
                Month = month,
                Year = year
            };
        }

        public Attendance CreateAttendance(int employeeId, DateTime date, string status)
        {
            return new Attendance
            {
                EmployeeID = employeeId,
                Date = date,
                Status = status
            };
        }
    }
}
