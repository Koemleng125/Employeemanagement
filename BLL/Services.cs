using System;
using System.Collections.Generic;
using EmployeeMNM.DAL;
using EmployeeMNM.Models;
using EmployeeMNM.Observers;

namespace EmployeeMNM.BLL
{
    // ============================================================
    // Business Logic Layer
    // Validates inputs, enforces business rules, and calls DAL.
    // ============================================================

    // ── UserService ───────────────────────────────────────────────────────────
    public class UserService
    {
        private readonly UserRepository _repo = new UserRepository();

        /// <summary>Validates credentials and returns a User object, or null on failure.</summary>
        public User Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            return _repo.ValidateUser(username.Trim(), password.Trim());
        }
    }

    // ── DepartmentService ─────────────────────────────────────────────────────
    public class DepartmentService
    {
        private readonly DepartmentRepository _repo = new DepartmentRepository();
        private readonly DataChangeNotifier _notifier = DataChangeNotifier.Instance;

        public List<Department> GetAll() => _repo.GetAll();

        public bool Add(string name, string description)
        {
            ValidateName(name, "Department name");
            var dept = DefaultEntityFactory.Instance.CreateDepartment(name.Trim(), description?.Trim() ?? "");
            bool result = _repo.Insert(dept);
            if (result) _notifier.NotifyObservers(DataChangeType.DepartmentChanged, $"Department '{name}' added.");
            return result;
        }

        public bool Update(int id, string name, string description)
        {
            ValidateName(name, "Department name");
            var dept = new Department(id, name.Trim(), description?.Trim() ?? "");
            bool result = _repo.Update(dept);
            if (result) _notifier.NotifyObservers(DataChangeType.DepartmentChanged, $"Department '{name}' updated.");
            return result;
        }

        public bool Delete(int id)
        {
            bool result = _repo.Delete(id);
            if (result) _notifier.NotifyObservers(DataChangeType.DepartmentChanged, "Department deleted.");
            return result;
        }

        private void ValidateName(string name, string field)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException($"{field} is required.");
            if (name.Length > 100)
                throw new ArgumentException($"{field} cannot exceed 100 characters.");
        }
    }

    // ── PositionService ───────────────────────────────────────────────────────
    public class PositionService
    {
        private readonly PositionRepository _repo = new PositionRepository();
        private readonly DataChangeNotifier _notifier = DataChangeNotifier.Instance;

        public List<Position> GetAll() => _repo.GetAll();

        public bool Add(string name, decimal baseSalary)
        {
            ValidatePosition(name, baseSalary);
            var pos = DefaultEntityFactory.Instance.CreatePosition(name.Trim(), baseSalary);
            bool result = _repo.Insert(pos);
            if (result) _notifier.NotifyObservers(DataChangeType.PositionChanged, $"Position '{name}' added.");
            return result;
        }

        public bool Update(int id, string name, decimal baseSalary)
        {
            ValidatePosition(name, baseSalary);
            var pos = new Position(id, name.Trim(), baseSalary);
            bool result = _repo.Update(pos);
            if (result) _notifier.NotifyObservers(DataChangeType.PositionChanged, $"Position '{name}' updated.");
            return result;
        }

        public bool Delete(int id)
        {
            bool result = _repo.Delete(id);
            if (result) _notifier.NotifyObservers(DataChangeType.PositionChanged, "Position deleted.");
            return result;
        }

        private void ValidatePosition(string name, decimal salary)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Position name is required.");
            if (salary < 0)
                throw new ArgumentException("Base salary cannot be negative.");
        }
    }

    // ── EmployeeService ───────────────────────────────────────────────────────
    public class EmployeeService
    {
        private readonly EmployeeRepository _repo = new EmployeeRepository();
        private readonly DataChangeNotifier _notifier = DataChangeNotifier.Instance;

        public List<Employee> GetAll() => _repo.GetAll();
        public List<Employee> Search(string keyword) => _repo.Search(keyword);
        public int GetCount() => _repo.GetTotalCount();

        public bool Add(string name, string gender, string phone, string address,
                        int deptId, int posId, DateTime hireDate)
        {
            ValidateEmployee(name, gender, deptId, posId);
            var emp = DefaultEntityFactory.Instance.CreateEmployee(
                          name.Trim(), gender, phone?.Trim(), address?.Trim(),
                          deptId, posId, hireDate);
            bool result = _repo.Insert(emp);
            if (result) _notifier.NotifyObservers(DataChangeType.EmployeeAdded, $"Employee '{name}' added.");
            return result;
        }

        public bool Update(int id, string name, string gender, string phone, string address,
                           int deptId, int posId, DateTime hireDate)
        {
            ValidateEmployee(name, gender, deptId, posId);
            var emp = new Employee
            {
                EmployeeID = id,
                Name = name.Trim(),
                Gender = gender,
                Phone = phone?.Trim(),
                Address = address?.Trim(),
                DepartmentID = deptId,
                PositionID = posId,
                HireDate = hireDate
            };
            bool result = _repo.Update(emp);
            if (result) _notifier.NotifyObservers(DataChangeType.EmployeeUpdated, $"Employee '{name}' updated.");
            return result;
        }

        public bool Delete(int id)
        {
            bool result = _repo.Delete(id);
            if (result) _notifier.NotifyObservers(DataChangeType.EmployeeDeleted, "Employee deleted.");
            return result;
        }

        private void ValidateEmployee(string name, string gender, int deptId, int posId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Employee name is required.");
            if (string.IsNullOrWhiteSpace(gender))
                throw new ArgumentException("Gender is required.");
            if (deptId <= 0)
                throw new ArgumentException("Please select a department.");
            if (posId <= 0)
                throw new ArgumentException("Please select a position.");
        }

        internal object GetById(int selectedEmployeeId)
        {
            throw new NotImplementedException();
        }
    }

    // ── SalaryService ─────────────────────────────────────────────────────────
    public class SalaryService
    {
        private readonly SalaryRepository _repo = new SalaryRepository();
        private readonly DataChangeNotifier _notifier = DataChangeNotifier.Instance;

        public List<Salary> GetAll() => _repo.GetAll();
        public List<Salary> GetByEmployee(int employeeId) => _repo.GetByEmployee(employeeId);

        /// <summary>TotalSalary = BasicSalary + Bonus - Deduction</summary>
        public decimal CalculateTotal(decimal basic, decimal bonus, decimal deduction)
        {
            if (basic < 0) throw new ArgumentException("Basic salary cannot be negative.");
            if (bonus < 0) throw new ArgumentException("Bonus cannot be negative.");
            if (deduction < 0) throw new ArgumentException("Deduction cannot be negative.");
            return basic + bonus - deduction;
        }

        public bool Add(int empId, decimal basic, decimal bonus, decimal deduction, int month, int year)
        {
            ValidateSalary(empId, basic, bonus, deduction, month, year);
            var sal = DefaultEntityFactory.Instance.CreateSalary(empId, basic, bonus, deduction, month, year);
            bool result = _repo.Insert(sal);
            if (result) _notifier.NotifyObservers(DataChangeType.SalaryChanged, "Salary record added.");
            return result;
        }

        public bool Update(int salaryId, decimal basic, decimal bonus, decimal deduction)
        {
            if (basic < 0 || bonus < 0 || deduction < 0)
                throw new ArgumentException("Salary values cannot be negative.");
            var sal = new Salary { SalaryID = salaryId, BasicSalary = basic, Bonus = bonus, Deduction = deduction };
            bool result = _repo.Update(sal);
            if (result) _notifier.NotifyObservers(DataChangeType.SalaryChanged, "Salary record updated.");
            return result;
        }

        public bool Delete(int id)
        {
            bool result = _repo.Delete(id);
            if (result) _notifier.NotifyObservers(DataChangeType.SalaryChanged, "Salary record deleted.");
            return result;
        }

        private void ValidateSalary(int empId, decimal basic, decimal bonus, decimal deduction, int month, int year)
        {
            if (empId <= 0) throw new ArgumentException("Please select an employee.");
            if (basic < 0 || bonus < 0 || deduction < 0)
                throw new ArgumentException("Salary values cannot be negative.");
            if (month < 1 || month > 12) throw new ArgumentException("Invalid month.");
            if (year < 2000 || year > 2100) throw new ArgumentException("Invalid year.");
        }
    }

    // ── AttendanceService ─────────────────────────────────────────────────────
    public class AttendanceService
    {
        private readonly AttendanceRepository _repo = new AttendanceRepository();
        private readonly DataChangeNotifier _notifier = DataChangeNotifier.Instance;

        public List<Attendance> GetAll() => _repo.GetAll();
        public List<Attendance> GetByDate(DateTime d) => _repo.GetByDate(d);
        public DashboardStats GetDashboardStats() => _repo.GetDashboardStats();

        public bool Add(int empId, DateTime date, string status)
        {
            ValidateAttendance(empId, status);
            var att = DefaultEntityFactory.Instance.CreateAttendance(empId, date, status);
            bool result = _repo.Insert(att);
            if (result) _notifier.NotifyObservers(DataChangeType.AttendanceAdded,
                            $"Attendance ({status}) recorded.");
            return result;
        }

        public bool Update(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Status is required.");
            var att = new Attendance { AttendanceID = id, Status = status };
            bool result = _repo.Update(att);
            if (result) _notifier.NotifyObservers(DataChangeType.AttendanceUpdated, "Attendance updated.");
            return result;
        }

        public bool Delete(int id)
        {
            bool result = _repo.Delete(id);
            if (result) _notifier.NotifyObservers(DataChangeType.AttendanceDeleted, "Attendance deleted.");
            return result;
        }

        private void ValidateAttendance(int empId, string status)
        {
            if (empId <= 0) throw new ArgumentException("Please select an employee.");
            var validStatuses = new[] { "Present", "Absent", "Late" };
            if (Array.IndexOf(validStatuses, status) < 0)
                throw new ArgumentException("Status must be Present, Absent, or Late.");
        }
    }
}
