using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EmployeeMNM.DAL;
using EmployeeMNM.Models;

namespace EmployeeMNM.DAL
{
    // ============================================================
    // Repository Pattern – Data Access Layer
    // Each repository handles all CRUD for one aggregate/table.
    // ============================================================

    // ── Generic repository interface ──────────────────────────────────────────
    public interface IRepository<T>
    {
        List<T> GetAll();
        bool Insert(T entity);
        bool Update(T entity);
        bool Delete(int id);
    }

    // ======================================================================
    // UserRepository
    // ======================================================================
    public class UserRepository
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        /// <summary>Returns the User record matching username + password, or null.</summary>
        public User ValidateUser(string username, string password)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_ValidateUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                Username = reader["Username"].ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error validating user: " + ex.Message, ex);
            }
            return null;
        }
    }

    // ======================================================================
    // DepartmentRepository
    // ======================================================================
    public class DepartmentRepository : IRepository<Department>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        public List<Department> GetAll()
        {
            var list = new List<Department>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetAllDepartments", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Department
                            {
                                DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                                DepartmentName = reader["DepartmentName"].ToString(),
                                Description = reader["Description"]?.ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error loading departments: " + ex.Message, ex); }
            return list;
        }

        public bool Insert(Department dept)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_InsertDepartment", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DepartmentName", dept.DepartmentName);
                    cmd.Parameters.AddWithValue("@Description", (object)dept.Description ?? DBNull.Value);
                    cmd.ExecuteScalar();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error inserting department: " + ex.Message, ex); }
        }

        public bool Update(Department dept)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_UpdateDepartment", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DepartmentID", dept.DepartmentID);
                    cmd.Parameters.AddWithValue("@DepartmentName", dept.DepartmentName);
                    cmd.Parameters.AddWithValue("@Description", (object)dept.Description ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error updating department: " + ex.Message, ex); }
        }

        public bool Delete(int id)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_DeleteDepartment", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DepartmentID", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error deleting department: " + ex.Message, ex); }
        }
    }

    // ======================================================================
    // PositionRepository
    // ======================================================================
    public class PositionRepository : IRepository<Position>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        public List<Position> GetAll()
        {
            var list = new List<Position>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetAllPositions", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Position
                            {
                                PositionID = Convert.ToInt32(reader["PositionID"]),
                                PositionName = reader["PositionName"].ToString(),
                                BaseSalary = Convert.ToDecimal(reader["BaseSalary"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error loading positions: " + ex.Message, ex); }
            return list;
        }

        public bool Insert(Position pos)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_InsertPosition", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PositionName", pos.PositionName);
                    cmd.Parameters.AddWithValue("@BaseSalary", pos.BaseSalary);
                    cmd.ExecuteScalar();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error inserting position: " + ex.Message, ex); }
        }

        public bool Update(Position pos)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_UpdatePosition", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PositionID", pos.PositionID);
                    cmd.Parameters.AddWithValue("@PositionName", pos.PositionName);
                    cmd.Parameters.AddWithValue("@BaseSalary", pos.BaseSalary);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error updating position: " + ex.Message, ex); }
        }

        public bool Delete(int id)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_DeletePosition", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PositionID", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error deleting position: " + ex.Message, ex); }
        }
    }

    // ======================================================================
    // EmployeeRepository
    // ======================================================================
    public class EmployeeRepository : IRepository<Employee>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        private Employee MapEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                EmployeeID = Convert.ToInt32(reader["EmployeeID"]),
                Name = reader["Name"].ToString(),
                Gender = reader["Gender"].ToString(),
                Phone = reader["Phone"]?.ToString(),
                Address = reader["Address"]?.ToString(),
                DepartmentID = reader["DepartmentID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DepartmentID"]),
                DepartmentName = reader["DepartmentName"]?.ToString(),
                PositionID = reader["PositionID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PositionID"]),
                PositionName = reader["PositionName"]?.ToString(),
                BaseSalary = reader["BaseSalary"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["BaseSalary"]),
                HireDate = Convert.ToDateTime(reader["HireDate"])
            };
        }

        public List<Employee> GetAll()
        {
            var list = new List<Employee>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetAllEmployees", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(MapEmployee(reader));
                }
            }
            catch (Exception ex) { throw new Exception("Error loading employees: " + ex.Message, ex); }
            return list;
        }

        public List<Employee> Search(string keyword)
        {
            var list = new List<Employee>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_SearchEmployees", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Keyword", keyword ?? "");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(MapEmployee(reader));
                }
            }
            catch (Exception ex) { throw new Exception("Error searching employees: " + ex.Message, ex); }
            return list;
        }

        public int GetTotalCount()
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetTotalEmployees", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex) { throw new Exception("Error counting employees: " + ex.Message, ex); }
        }

        public bool Insert(Employee emp)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_InsertEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", emp.Name);
                    cmd.Parameters.AddWithValue("@Gender", emp.Gender);
                    cmd.Parameters.AddWithValue("@Phone", (object)emp.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object)emp.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DepartmentID", emp.DepartmentID);
                    cmd.Parameters.AddWithValue("@PositionID", emp.PositionID);
                    cmd.Parameters.AddWithValue("@HireDate", emp.HireDate.Date);
                    cmd.ExecuteScalar();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error inserting employee: " + ex.Message, ex); }
        }

        public bool Update(Employee emp)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_UpdateEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeID", emp.EmployeeID);
                    cmd.Parameters.AddWithValue("@Name", emp.Name);
                    cmd.Parameters.AddWithValue("@Gender", emp.Gender);
                    cmd.Parameters.AddWithValue("@Phone", (object)emp.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object)emp.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DepartmentID", emp.DepartmentID);
                    cmd.Parameters.AddWithValue("@PositionID", emp.PositionID);
                    cmd.Parameters.AddWithValue("@HireDate", emp.HireDate.Date);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error updating employee: " + ex.Message, ex); }
        }

        public bool Delete(int id)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeID", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error deleting employee: " + ex.Message, ex); }
        }
    }

    // ======================================================================
    // SalaryRepository
    // ======================================================================
    public class SalaryRepository : IRepository<Salary>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        private Salary MapSalary(SqlDataReader r) => new Salary
        {
            SalaryID = Convert.ToInt32(r["SalaryID"]),
            EmployeeID = Convert.ToInt32(r["EmployeeID"]),
            EmployeeName = r["EmployeeName"].ToString(),
            BasicSalary = Convert.ToDecimal(r["BasicSalary"]),
            Bonus = Convert.ToDecimal(r["Bonus"]),
            Deduction = Convert.ToDecimal(r["Deduction"]),
            Month = Convert.ToInt32(r["Month"]),
            Year = Convert.ToInt32(r["Year"])
        };

        public List<Salary> GetAll()
        {
            var list = new List<Salary>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetAllSalaries", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapSalary(r));
                }
            }
            catch (Exception ex) { throw new Exception("Error loading salaries: " + ex.Message, ex); }
            return list;
        }

        public List<Salary> GetByEmployee(int employeeId)
        {
            var list = new List<Salary>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetSalaryByEmployee", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapSalary(r));
                }
            }
            catch (Exception ex) { throw new Exception("Error loading employee salaries: " + ex.Message, ex); }
            return list;
        }

        public bool Insert(Salary s)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_InsertSalary", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeID", s.EmployeeID);
                    cmd.Parameters.AddWithValue("@BasicSalary", s.BasicSalary);
                    cmd.Parameters.AddWithValue("@Bonus", s.Bonus);
                    cmd.Parameters.AddWithValue("@Deduction", s.Deduction);
                    cmd.Parameters.AddWithValue("@Month", s.Month);
                    cmd.Parameters.AddWithValue("@Year", s.Year);
                    cmd.ExecuteScalar();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error inserting salary: " + ex.Message, ex); }
        }

        public bool Update(Salary s)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_UpdateSalary", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SalaryID", s.SalaryID);
                    cmd.Parameters.AddWithValue("@BasicSalary", s.BasicSalary);
                    cmd.Parameters.AddWithValue("@Bonus", s.Bonus);
                    cmd.Parameters.AddWithValue("@Deduction", s.Deduction);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error updating salary: " + ex.Message, ex); }
        }

        public bool Delete(int id)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_DeleteSalary", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SalaryID", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error deleting salary: " + ex.Message, ex); }
        }
    }

    // ======================================================================
    // AttendanceRepository
    // ======================================================================
    public class AttendanceRepository : IRepository<Attendance>
    {
        private readonly DatabaseConnection _db = DatabaseConnection.Instance;

        private Attendance MapAttendance(SqlDataReader r) => new Attendance
        {
            AttendanceID = Convert.ToInt32(r["AttendanceID"]),
            EmployeeID = Convert.ToInt32(r["EmployeeID"]),
            EmployeeName = r["EmployeeName"].ToString(),
            Date = Convert.ToDateTime(r["Date"]),
            Status = r["Status"].ToString()
        };

        public List<Attendance> GetAll()
        {
            var list = new List<Attendance>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetAllAttendance", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapAttendance(r));
                }
            }
            catch (Exception ex) { throw new Exception("Error loading attendance: " + ex.Message, ex); }
            return list;
        }

        public List<Attendance> GetByDate(DateTime date)
        {
            var list = new List<Attendance>();
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetAttendanceByDate", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    using (SqlDataReader r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapAttendance(r));
                }
            }
            catch (Exception ex) { throw new Exception("Error loading attendance by date: " + ex.Message, ex); }
            return list;
        }

        public bool Insert(Attendance a)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_InsertAttendance", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeID", a.EmployeeID);
                    cmd.Parameters.AddWithValue("@Date", a.Date.Date);
                    cmd.Parameters.AddWithValue("@Status", a.Status);
                    cmd.ExecuteScalar();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error inserting attendance: " + ex.Message, ex); }
        }

        public bool Update(Attendance a)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_UpdateAttendance", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AttendanceID", a.AttendanceID);
                    cmd.Parameters.AddWithValue("@Status", a.Status);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error updating attendance: " + ex.Message, ex); }
        }

        public bool Delete(int id)
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_DeleteAttendance", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AttendanceID", id);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { throw new Exception("Error deleting attendance: " + ex.Message, ex); }
        }

        public DashboardStats GetDashboardStats()
        {
            try
            {
                using (SqlConnection conn = _db.GetConnection())
                using (SqlCommand cmd = new SqlCommand("sp_GetDashboardStats", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            return new DashboardStats
                            {
                                TotalEmployees = Convert.ToInt32(r["TotalEmployees"]),
                                TotalDepartments = Convert.ToInt32(r["TotalDepartments"]),
                                TotalPositions = Convert.ToInt32(r["TotalPositions"]),
                                PresentToday = Convert.ToInt32(r["PresentToday"]),
                                AbsentToday = Convert.ToInt32(r["AbsentToday"]),
                                LateToday = Convert.ToInt32(r["LateToday"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex) { throw new Exception("Error loading dashboard stats: " + ex.Message, ex); }
            return new DashboardStats();
        }
    }
}
