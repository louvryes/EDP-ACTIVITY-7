using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Text;
using System.Security.Cryptography;

namespace PayrollManagementSystem
{
    public class DatabaseHelper
    {
        // Public connection string - XAMPP MySQL configuration
        private string connectionString = "Server=localhost;Database=payroll_db;Uid=root;Pwd=;";

        private static DatabaseHelper instance;
        private MySqlConnection connection;

        // Singleton pattern
        public static DatabaseHelper GetInstance()
        {
            if (instance == null)
                instance = new DatabaseHelper();
            return instance;
        }

        private DatabaseHelper()
        {
            connection = new MySqlConnection(connectionString);
        }

        // Get connection
        public MySqlConnection GetConnection()
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();
            return connection;
        }

        // Close connection
        public void CloseConnection()
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }

        // Test database connection
        public bool TestConnection()
        {
            try
            {
                GetConnection();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection error: {ex.Message}");
                return false;
            }
            finally
            {
                CloseConnection();
            }
        }

        // Execute Non-Query (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, GetConnection()))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        // Execute Scalar (returns single value)
        public object ExecuteScalar(string query, MySqlParameter[] parameters = null)
        {
            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, GetConnection()))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
        }

        // Execute Query and return DataTable
        public DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlDataAdapter adapter = new MySqlDataAdapter())
                {
                    using (MySqlCommand cmd = new MySqlCommand(query, GetConnection()))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);
                        adapter.SelectCommand = cmd;
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error: {ex.Message}");
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }

        // =====================================================
        // REPORT GENERATOR METHOD (UPDATED WITH NEW REPORT TYPES)
        // =====================================================

        /// <summary>
        /// Generates report based on type and date range
        /// </summary>
        public DataTable GenerateReport(string reportType, DateTime startDate, DateTime endDate)
        {
            string query = "";

            switch (reportType)
            {
                case "Payroll Summary per Employee (Monthly)":
                    query = @"SELECT 
                                DATE_FORMAT(pp.pay_date, '%Y-%m') AS month,
                                e.employee_code,
                                CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                d.dept_name AS department,
                                e.position,
                                pr.basic_pay,
                                pr.overtime_pay,
                                pr.allowances,
                                pr.gross_pay,
                                pr.sss_contribution,
                                pr.philhealth,
                                pr.pagibig,
                                pr.withholding_tax,
                                pr.other_deductions,
                                pr.total_deductions,
                                pr.net_pay
                            FROM payroll_records pr
                            JOIN employees e ON pr.employee_id = e.employee_id
                            JOIN departments d ON e.department_id = d.department_id
                            JOIN payroll_periods pp ON pr.period_id = pp.period_id
                            WHERE pp.pay_date BETWEEN @startDate AND @endDate
                            ORDER BY pp.pay_date DESC, d.dept_name, e.last_name";
                    break;

                case "Leave Credits Used (Monthly Report)":
                    query = @"SELECT 
                                DATE_FORMAT(lr.start_date, '%Y-%m') AS month,
                                e.employee_code,
                                CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                d.dept_name AS department,
                                lt.leave_name AS leave_type,
                                lr.start_date,
                                lr.end_date,
                                lr.total_days,
                                lr.reason,
                                lr.status,
                                lr.approval_date
                            FROM leave_requests lr
                            JOIN employees e ON lr.employee_id = e.employee_id
                            JOIN departments d ON e.department_id = d.department_id
                            JOIN leave_types lt ON lr.leave_type_id = lt.leave_type_id
                            WHERE lr.start_date BETWEEN @startDate AND @endDate
                            AND lr.status = 'Approved'
                            ORDER BY lr.start_date DESC";
                    break;

                case "Deduction Reports (Monthly)":
                    query = @"SELECT 
                                DATE_FORMAT(pp.pay_date, '%Y-%m') AS month,
                                e.employee_code,
                                CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                d.dept_name AS department,
                                pr.sss_contribution,
                                pr.philhealth,
                                pr.pagibig,
                                pr.withholding_tax,
                                pr.other_deductions,
                                pr.total_deductions,
                                pr.gross_pay,
                                ROUND((pr.total_deductions / NULLIF(pr.gross_pay, 0)) * 100, 2) AS deduction_rate_pct
                            FROM payroll_records pr
                            JOIN employees e ON pr.employee_id = e.employee_id
                            JOIN departments d ON e.department_id = d.department_id
                            JOIN payroll_periods pp ON pr.period_id = pp.period_id
                            WHERE pp.pay_date BETWEEN @startDate AND @endDate
                            ORDER BY pp.pay_date DESC, pr.total_deductions DESC";
                    break;

                // Keep existing report types for backward compatibility
                case "Payroll Summary":
                    query = @"SELECT 
                                pp.period_name,
                                pp.pay_date,
                                e.employee_code,
                                CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                d.dept_name AS department,
                                e.position,
                                pr.basic_pay,
                                pr.overtime_pay,
                                pr.allowances,
                                pr.gross_pay,
                                pr.sss_contribution,
                                pr.philhealth,
                                pr.pagibig,
                                pr.withholding_tax,
                                pr.other_deductions,
                                pr.total_deductions,
                                pr.net_pay
                            FROM payroll_records pr
                            JOIN employees e ON pr.employee_id = e.employee_id
                            JOIN departments d ON e.department_id = d.department_id
                            JOIN payroll_periods pp ON pr.period_id = pp.period_id
                            WHERE pp.pay_date BETWEEN @startDate AND @endDate
                            ORDER BY pp.pay_date DESC, d.dept_name, e.last_name";
                    break;

                case "Deduction Report":
                    query = @"SELECT 
                                pp.period_name,
                                pp.pay_date,
                                CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                d.dept_name AS department,
                                pr.gross_pay,
                                pr.sss_contribution,
                                pr.philhealth,
                                pr.pagibig,
                                pr.withholding_tax,
                                pr.other_deductions,
                                pr.total_deductions,
                                ROUND((pr.total_deductions / NULLIF(pr.gross_pay, 0)) * 100, 2) AS deduction_rate_pct
                            FROM payroll_records pr
                            JOIN employees e ON pr.employee_id = e.employee_id
                            JOIN departments d ON e.department_id = d.department_id
                            JOIN payroll_periods pp ON pr.period_id = pp.period_id
                            WHERE pp.pay_date BETWEEN @startDate AND @endDate
                            ORDER BY pp.pay_date DESC, pr.total_deductions DESC";
                    break;

                case "Department Totals":
                    query = @"SELECT 
                                pp.period_name,
                                pp.pay_date,
                                d.dept_name AS department,
                                d.dept_code,
                                COUNT(pr.record_id) AS headcount,
                                SUM(pr.gross_pay) AS total_gross_pay,
                                SUM(pr.total_deductions) AS total_deductions,
                                SUM(pr.net_pay) AS total_net_pay,
                                AVG(pr.net_pay) AS avg_net_pay,
                                MAX(pr.net_pay) AS highest_net_pay,
                                MIN(pr.net_pay) AS lowest_net_pay,
                                SUM(pr.overtime_pay) AS total_overtime_pay
                            FROM payroll_records pr
                            JOIN employees e ON pr.employee_id = e.employee_id
                            JOIN departments d ON e.department_id = d.department_id
                            JOIN payroll_periods pp ON pr.period_id = pp.period_id
                            WHERE pp.pay_date BETWEEN @startDate AND @endDate
                            GROUP BY pp.period_id, d.department_id
                            ORDER BY pp.pay_date DESC, total_net_pay DESC";
                    break;

                case "Employee Payroll Summary":
                    query = @"SELECT 
                                e.employee_code,
                                CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                e.position,
                                d.dept_name AS department,
                                sg.grade_code,
                                pp.period_name,
                                pp.pay_date,
                                pr.days_worked,
                                pr.overtime_hours,
                                pr.basic_pay,
                                pr.overtime_pay,
                                pr.allowances,
                                pr.gross_pay,
                                pr.sss_contribution,
                                pr.philhealth,
                                pr.pagibig,
                                pr.withholding_tax,
                                pr.other_deductions,
                                pr.total_deductions,
                                pr.net_pay,
                                pr.payment_method
                            FROM payroll_records pr
                            JOIN employees e ON pr.employee_id = e.employee_id
                            JOIN departments d ON e.department_id = d.department_id
                            JOIN salary_grades sg ON e.grade_id = sg.grade_id
                            JOIN payroll_periods pp ON pr.period_id = pp.period_id
                            WHERE pp.pay_date BETWEEN @startDate AND @endDate
                            ORDER BY pp.pay_date DESC, d.dept_name, e.last_name";
                    break;

                default:
                    throw new ArgumentException($"Unknown report type: {reportType}");
            }

            MySqlParameter[] parameters = {
                new MySqlParameter("@startDate", startDate),
                new MySqlParameter("@endDate", endDate)
            };

            return ExecuteQuery(query, parameters);
        }

        // =====================================================
        // LEAVE MANAGEMENT METHODS (NEW)
        // =====================================================

        /// <summary>
        /// Get employee leave credits
        /// </summary>
        public DataTable GetEmployeeLeaveCredits(int employeeId, int year)
        {
            string query = @"SELECT lt.leave_name, lt.leave_code, 
                                    elc.total_credits, elc.used_credits, elc.remaining_credits
                             FROM employee_leave_credits elc
                             JOIN leave_types lt ON elc.leave_type_id = lt.leave_type_id
                             WHERE elc.employee_id = @employeeId AND elc.year = @year";
            MySqlParameter[] parameters = {
                new MySqlParameter("@employeeId", employeeId),
                new MySqlParameter("@year", year)
            };
            return ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Get leave requests for an employee
        /// </summary>
        public DataTable GetEmployeeLeaveRequests(int employeeId)
        {
            string query = @"SELECT lr.leave_request_id, lt.leave_name, lr.start_date, lr.end_date, 
                                    lr.total_days, lr.reason, lr.status, lr.created_at
                             FROM leave_requests lr
                             JOIN leave_types lt ON lr.leave_type_id = lt.leave_type_id
                             WHERE lr.employee_id = @employeeId
                             ORDER BY lr.created_at DESC";
            MySqlParameter[] parameters = { new MySqlParameter("@employeeId", employeeId) };
            return ExecuteQuery(query, parameters);
        }

        /// <summary>
        /// Get all leave requests (for HR/Admin)
        /// </summary>
        public DataTable GetAllLeaveRequests(string status = null)
        {
            string query = @"SELECT lr.leave_request_id, e.employee_code, 
                                    CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                    d.dept_name AS department,
                                    lt.leave_name, lr.start_date, lr.end_date, 
                                    lr.total_days, lr.reason, lr.status, lr.created_at
                             FROM leave_requests lr
                             JOIN employees e ON lr.employee_id = e.employee_id
                             JOIN departments d ON e.department_id = d.department_id
                             JOIN leave_types lt ON lr.leave_type_id = lt.leave_type_id";
            if (!string.IsNullOrEmpty(status))
                query += $" WHERE lr.status = '{status}'";
            query += " ORDER BY lr.created_at DESC";
            return ExecuteQuery(query);
        }

        /// <summary>
        /// Submit leave request
        /// </summary>
        public bool SubmitLeaveRequest(int employeeId, int leaveTypeId, DateTime startDate, DateTime endDate, decimal totalDays, string reason)
        {
            string query = @"INSERT INTO leave_requests (employee_id, leave_type_id, start_date, end_date, total_days, reason, status) 
                             VALUES (@employeeId, @leaveTypeId, @startDate, @endDate, @totalDays, @reason, 'Pending')";
            MySqlParameter[] parameters = {
                new MySqlParameter("@employeeId", employeeId),
                new MySqlParameter("@leaveTypeId", leaveTypeId),
                new MySqlParameter("@startDate", startDate),
                new MySqlParameter("@endDate", endDate),
                new MySqlParameter("@totalDays", totalDays),
                new MySqlParameter("@reason", reason)
            };
            return ExecuteNonQuery(query, parameters) > 0;
        }

        /// <summary>
        /// Approve or reject leave request (for HR/Admin)
        /// </summary>
        public bool UpdateLeaveRequestStatus(int leaveRequestId, string status, int approvedBy, string remarks = null)
        {
            // First update the leave request
            string query = @"UPDATE leave_requests SET status = @status, approved_by = @approvedBy, 
                             approval_date = NOW(), remarks = @remarks 
                             WHERE leave_request_id = @leaveRequestId";
            MySqlParameter[] parameters = {
                new MySqlParameter("@status", status),
                new MySqlParameter("@approvedBy", approvedBy),
                new MySqlParameter("@remarks", remarks ?? ""),
                new MySqlParameter("@leaveRequestId", leaveRequestId)
            };

            int result = ExecuteNonQuery(query, parameters);

            // If approved, update leave credits
            if (status == "Approved" && result > 0)
            {
                // Get employee_id and total_days from the leave request
                DataTable dt = ExecuteQuery($"SELECT employee_id, total_days, leave_type_id FROM leave_requests WHERE leave_request_id = {leaveRequestId}");
                if (dt.Rows.Count > 0)
                {
                    int employeeId = Convert.ToInt32(dt.Rows[0]["employee_id"]);
                    decimal totalDays = Convert.ToDecimal(dt.Rows[0]["total_days"]);
                    int leaveTypeId = Convert.ToInt32(dt.Rows[0]["leave_type_id"]);
                    int year = DateTime.Now.Year;

                    // Update used_credits and remaining_credits
                    string updateCredits = @"UPDATE employee_leave_credits 
                                             SET used_credits = used_credits + @totalDays,
                                                 remaining_credits = total_credits - (used_credits + @totalDays)
                                             WHERE employee_id = @employeeId AND year = @year AND leave_type_id = @leaveTypeId";
                    MySqlParameter[] creditParams = {
                        new MySqlParameter("@totalDays", totalDays),
                        new MySqlParameter("@employeeId", employeeId),
                        new MySqlParameter("@year", year),
                        new MySqlParameter("@leaveTypeId", leaveTypeId)
                    };
                    ExecuteNonQuery(updateCredits, creditParams);
                }
            }

            return result > 0;
        }

        /// <summary>
        /// Get leave types
        /// </summary>
        public DataTable GetLeaveTypes()
        {
            return ExecuteQuery("SELECT leave_type_id, leave_name, default_credits FROM leave_types ORDER BY leave_type_id");
        }

        /// <summary>
        /// Get employee ID from user account
        /// </summary>
        public int GetEmployeeIdFromUser(int userId)
        {
            string username = GetUsernameById(userId);
            DataTable dt = ExecuteQuery($"SELECT employee_id FROM employees WHERE email LIKE '%{username}%' OR employee_code = '{username}'");
            if (dt.Rows.Count > 0)
                return Convert.ToInt32(dt.Rows[0]["employee_id"]);
            return 0;
        }

        /// <summary>
        /// Get username by user ID
        /// </summary>
        private string GetUsernameById(int userId)
        {
            DataTable dt = ExecuteQuery($"SELECT username FROM users WHERE user_id = {userId}");
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["username"].ToString();
            return "";
        }

        // =====================================================
        // USER AUTHENTICATION METHODS
        // =====================================================

        // Authenticate user
        public bool AuthenticateUser(string username, string password)
        {
            string query = "SELECT password_hash, status, failed_attempts, user_id FROM users WHERE username = @username";
            MySqlParameter[] parameters = { new MySqlParameter("@username", username) };

            DataTable result = ExecuteQuery(query, parameters);

            if (result.Rows.Count == 0)
                return false;

            DataRow row = result.Rows[0];

            // Check if account is active
            if (row["status"].ToString() != "Active")
                return false;

            // Verify password using BCrypt
            string storedHash = row["password_hash"].ToString();

            // Handle temp placeholder
            if (storedHash == "temp_placeholder")
            {
                if (password == "Admin123!")
                {
                    // Update to proper hash
                    string newHash = BCrypt.Net.BCrypt.HashPassword(password);
                    string updateQuery = "UPDATE users SET password_hash = @hash WHERE username = @username";
                    MySqlParameter[] updateParams = {
                        new MySqlParameter("@hash", newHash),
                        new MySqlParameter("@username", username)
                    };
                    ExecuteNonQuery(updateQuery, updateParams);
                    return true;
                }
                return false;
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(password, storedHash);

            if (isValid)
            {
                // Reset failed attempts and update last login
                string updateQuery = "UPDATE users SET failed_attempts = 0, last_login = NOW() WHERE username = @username";
                ExecuteNonQuery(updateQuery, parameters);
                return true;
            }
            else
            {
                // Increment failed attempts
                int attempts = Convert.ToInt32(row["failed_attempts"]) + 1;
                string updateQuery = "UPDATE users SET failed_attempts = @attempts WHERE username = @username";
                MySqlParameter[] updateParams = {
                    new MySqlParameter("@attempts", attempts),
                    new MySqlParameter("@username", username)
                };
                ExecuteNonQuery(updateQuery, updateParams);
                return false;
            }
        }

        // Get user by username
        public DataRow GetUserByUsername(string username)
        {
            string query = "SELECT * FROM users WHERE username = @username";
            MySqlParameter[] parameters = { new MySqlParameter("@username", username) };
            DataTable dt = ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }

        // Get user by email
        public DataRow GetUserByEmail(string email)
        {
            string query = "SELECT * FROM users WHERE email = @email";
            MySqlParameter[] parameters = { new MySqlParameter("@email", email) };
            DataTable dt = ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }

        // Create new user account
        public bool CreateUser(string username, string password, string email, string fullName, string role)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            string query = @"INSERT INTO users (username, password_hash, email, full_name, role, status) 
                            VALUES (@username, @password, @email, @fullname, @role, 'Active')";

            MySqlParameter[] parameters = {
                new MySqlParameter("@username", username),
                new MySqlParameter("@password", hashedPassword),
                new MySqlParameter("@email", email),
                new MySqlParameter("@fullname", fullName),
                new MySqlParameter("@role", role)
            };

            try
            {
                int result = ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        // Update user account
        public bool UpdateUser(int userId, string email, string fullName, string role, string status)
        {
            string query = @"UPDATE users SET email = @email, full_name = @fullname, 
                            role = @role, status = @status WHERE user_id = @userId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@userId", userId),
                new MySqlParameter("@email", email),
                new MySqlParameter("@fullname", fullName),
                new MySqlParameter("@role", role),
                new MySqlParameter("@status", status)
            };

            try
            {
                int result = ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        // Change password
        public bool ChangePassword(int userId, string newPassword)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
            string query = "UPDATE users SET password_hash = @password WHERE user_id = @userId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@userId", userId),
                new MySqlParameter("@password", hashedPassword)
            };

            try
            {
                int result = ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        // Set password reset token
        public bool SetResetToken(string email, string token, DateTime expiry)
        {
            string query = "UPDATE users SET reset_token = @token, reset_token_expiry = @expiry WHERE email = @email";

            MySqlParameter[] parameters = {
                new MySqlParameter("@token", token),
                new MySqlParameter("@expiry", expiry),
                new MySqlParameter("@email", email)
            };

            try
            {
                int result = ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        // Verify reset token
        public bool VerifyResetToken(string token, out string email)
        {
            email = null;
            string query = "SELECT email FROM users WHERE reset_token = @token AND reset_token_expiry > NOW()";

            MySqlParameter[] parameters = { new MySqlParameter("@token", token) };
            DataTable dt = ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                email = dt.Rows[0]["email"].ToString();
                return true;
            }
            return false;
        }

        // Reset password using token
        public bool ResetPassword(string token, string newPassword)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
            string query = "UPDATE users SET password_hash = @password, reset_token = NULL, reset_token_expiry = NULL WHERE reset_token = @token";

            MySqlParameter[] parameters = {
                new MySqlParameter("@password", hashedPassword),
                new MySqlParameter("@token", token)
            };

            try
            {
                int result = ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        // Log user activity
        public void LogActivity(int userId, string action, string details = null, string ipAddress = null)
        {
            string query = @"INSERT INTO user_activity_log (user_id, action, details, ip_address) 
                            VALUES (@userId, @action, @details, @ip)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@userId", userId),
                new MySqlParameter("@action", action),
                new MySqlParameter("@details", details ?? ""),
                new MySqlParameter("@ip", ipAddress ?? "Unknown")
            };

            try
            {
                ExecuteNonQuery(query, parameters);
            }
            catch { }
        }

        // Get all users
        public DataTable GetAllUsers()
        {
            string query = "SELECT user_id, username, email, full_name, role, status, last_login, created_at FROM users ORDER BY user_id";
            return ExecuteQuery(query);
        }

        // Set user status (Active/Inactive)
        public bool SetUserStatus(int userId, bool isActive)
        {
            string status = isActive ? "Active" : "Inactive";
            string query = "UPDATE users SET status = @status WHERE user_id = @userId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@status", status),
                new MySqlParameter("@userId", userId)
            };

            try
            {
                int result = ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        // =====================================================
        // DASHBOARD METHODS
        // =====================================================

        public int GetTotalActiveEmployees()
        {
            string query = "SELECT COUNT(*) FROM employees WHERE status = 'Active'";
            return Convert.ToInt32(ExecuteScalar(query));
        }

        public int GetTotalDepartments()
        {
            string query = "SELECT COUNT(*) FROM departments WHERE is_active = 1";
            return Convert.ToInt32(ExecuteScalar(query));
        }

        public int GetTotalPayrollPeriods()
        {
            string query = "SELECT COUNT(*) FROM payroll_periods";
            return Convert.ToInt32(ExecuteScalar(query));
        }

        public decimal GetCurrentMonthPayroll()
        {
            string query = @"SELECT SUM(net_pay) FROM payroll_records pr 
                            JOIN payroll_periods pp ON pr.period_id = pp.period_id 
                            WHERE MONTH(pp.pay_date) = MONTH(CURDATE()) 
                            AND YEAR(pp.pay_date) = YEAR(CURDATE())";
            object result = ExecuteScalar(query);
            return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }

        public DataTable GetRecentActivities(int limit = 10)
        {
            string query = @"SELECT ul.action, ul.timestamp, u.username, u.full_name
                            FROM user_activity_log ul
                            JOIN users u ON ul.user_id = u.user_id
                            ORDER BY ul.timestamp DESC LIMIT @limit";
            MySqlParameter[] parameters = { new MySqlParameter("@limit", limit) };
            return ExecuteQuery(query, parameters);
        }

        // =====================================================
        // HELPER METHODS FOR REPORTS
        // =====================================================

        public DataTable GetEmployees()
        {
            string query = @"SELECT e.employee_id, e.employee_code, e.first_name, e.last_name, 
                                    e.email, e.phone, d.dept_name, e.position, e.employment_type, 
                                    e.basic_salary, e.status
                             FROM employees e
                             JOIN departments d ON e.department_id = d.department_id";
            return ExecuteQuery(query);
        }

        public DataTable GetDepartments()
        {
            string query = "SELECT department_id, dept_name FROM departments WHERE is_active = 1";
            return ExecuteQuery(query);
        }

        public DataTable GetPayrollPeriods()
        {
            string query = "SELECT period_id, period_name, pay_date FROM payroll_periods ORDER BY period_id DESC";
            return ExecuteQuery(query);
        }
    }
}