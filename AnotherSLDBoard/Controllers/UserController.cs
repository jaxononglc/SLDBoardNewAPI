// =============================================
// USER CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        private static string HashMD5(string input)
        {
            using MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = md5.ComputeHash(inputBytes);
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hashBytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class UserModel
        {
            public int UserID { get; set; }
            public string SarawakID { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string? GoogleSubjectID { get; set; }
            public string FullName { get; set; } = string.Empty;
            public DateTime? DateOfBirth { get; set; }
            public int? CompanyID { get; set; }
            public bool IsActive { get; set; }
            public int? ThemeID { get; set; }
            public int? LanguageID { get; set; }
            public bool NotificationEnabled { get; set; }
            public string? Timezone { get; set; }
            public int? DepartmentID { get; set; }
            public DateTime? LastLoginDate { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class UserInsertModel
        {
            public string SarawakID { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string? GoogleSubjectID { get; set; }
            public string HashedPassword { get; set; }
            public string FullName { get; set; } = string.Empty;
            public DateTime? DateOfBirth { get; set; }
            public int? CompanyID { get; set; }
            public bool IsActive { get; set; } = true;
            public int? ThemeID { get; set; }
            public int? LanguageID { get; set; }
            public bool NotificationEnabled { get; set; } = true;
            public string? Timezone { get; set; }
            public int? DepartmentID { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class UserUpdateModel : UserInsertModel
        {
            public int UserID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class LoginModel
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty; // plain, not hashed
        }

        public class GoogleLoginModel
        {
            public string Email { get; set; } = string.Empty;
            public string GoogleSubjectID { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
        }

        public class ChangePasswordModel
        {
            public int UserID { get; set; }
            public string OldHashedPassword { get; set; } = string.Empty;
            public string NewHashedPassword { get; set; } = string.Empty;
            public int? LastModifiedBy { get; set; }
        }

        public class ResetPasswordModel
        {
            public int UserID { get; set; }
            public string NewHashedPassword { get; set; } = string.Empty;
            public int AdminID { get; set; }
        }

        public class UserSearchModel
        {
            public string? Keyword { get; set; }
            public int? DepartmentID { get; set; }
            public int? CompanyID { get; set; }
            public bool? IsActive { get; set; }
        }

        // ─────────────────────────────────────
        // GET: api/User
        // Get all users
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = new List<UserModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllUsers", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    users.Add(MapUser(reader));

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/User/{id}
        // Get user by ID
        // ─────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetUserByID(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetUserByID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(MapUser(reader));

                return NotFound(new { message = $"User ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/User/department/{departmentId}
        // Get users by department
        // ─────────────────────────────────────
        [HttpGet("department/{departmentId}")]
        public IActionResult GetUsersByDepartmentID(int departmentId)
        {
            var users = new List<UserModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetUsersByDepartmentID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DepartmentID", departmentId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    users.Add(MapUser(reader));

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/User/company/{companyId}
        // Get users by company
        // ─────────────────────────────────────
        [HttpGet("company/{companyId}")]
        public IActionResult GetUsersByCompanyID(int companyId)
        {
            var users = new List<UserModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetUsersByCompanyID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CompanyID", companyId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    users.Add(MapUser(reader));

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/User/{id}/roles
        // Get all roles for a user
        // ─────────────────────────────────────
        [HttpGet("{id}/roles")]
        public IActionResult GetUserRoles(int id)
        {
            var roles = new List<object>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetUserRoles", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    roles.Add(new
                    {
                        RoleID = reader["RoleID"],
                        RoleName = reader["RoleName"],
                        RoleDescription = reader["RoleDescription"]
                    });
                }
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/User/{id}/permissions
        // Get all permissions for a user
        // ─────────────────────────────────────
        [HttpGet("{id}/permissions")]
        public IActionResult GetUserPermissions(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetUserPermissions", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Ok(new
                    {
                        UserID = reader["UserID"],
                        FullName = reader["FullName"],
                        Roles = reader["Roles"],
                        CanViewProject = reader["CanViewProject"],
                        CanCreateProject = reader["CanCreateProject"],
                        CanEditProject = reader["CanEditProject"],
                        CanDeleteProject = reader["CanDeleteProject"],
                        CanApproveProject = reader["CanApproveProject"],
                        CanViewTask = reader["CanViewTask"],
                        CanCreateTask = reader["CanCreateTask"],
                        CanAssignTask = reader["CanAssignTask"],
                        CanViewBudget = reader["CanViewBudget"],
                        CanApproveBudget = reader["CanApproveBudget"],
                        CanViewExpenditure = reader["CanViewExpenditure"],
                        CanApproveExpenditure = reader["CanApproveExpenditure"],
                        CanManageUsers = reader["CanManageUsers"]
                    });
                }
                return NotFound(new { message = $"User ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/User/search
        // Search users
        // ─────────────────────────────────────
        [HttpPost("search")]
        public IActionResult SearchUsers([FromBody] UserSearchModel model)
        {
            var users = new List<UserModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_SearchUsers", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Keyword", (object?)model.Keyword ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DepartmentID", (object?)model.DepartmentID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyID", (object?)model.CompanyID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", (object?)model.IsActive ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    users.Add(MapUser(reader));

                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/User/login
        // Login
        // ─────────────────────────────────────
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            try
            {
                string hashedPassword = HashMD5(model.Password); // hash here

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_Login", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", model.Email);          // ✅ Email
                cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var success = Convert.ToInt32(reader["LoginSuccess"]);
                    var resultCode = reader["ResultCode"].ToString();
                    var message = reader["Message"].ToString();

                    if (success == 1)
                    {
                        return Ok(new
                        {
                            LoginSuccess = true,
                            ResultCode = resultCode,
                            Message = message,
                            UserID = reader["UserID"],
                            SarawakID = reader["SarawakID"],
                            Email = reader["Email"],
                            FullName = reader["FullName"],
                            DepartmentID = reader["DepartmentID"],
                            CompanyID = reader["CompanyID"],
                            IsActive = reader["IsActive"]
                        });
                    }

                    return Unauthorized(new
                    {
                        LoginSuccess = false,
                        ResultCode = resultCode,
                        Message = message
                    });
                }

                return Unauthorized(new { message = "Invalid credentials." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/User/google-login
        // GoogleLogin
        // ─────────────────────────────────────
        [HttpPost("google-login")]
        public IActionResult GoogleLogin([FromBody] GoogleLoginModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                // You will need to create this Stored Procedure in SQL
                using var cmd = new SqlCommand("usp_GoogleLogin", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@GoogleSubjectID", model.GoogleSubjectID);
                cmd.Parameters.AddWithValue("@FullName", model.FullName);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    // Re-use your existing MapUser helper
                    var user = MapUser(reader);
                    return Ok(new
                    {
                        LoginSuccess = true,
                        Message = "Logged in via Google",
                        User = user
                    });
                }
                return Unauthorized(new { message = "Google login failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/User/check-email?email=
        // Check if email exists
        // ─────────────────────────────────────
        [HttpGet("check-email")]
        public IActionResult CheckEmailExists([FromQuery] string email)
        {
            // Backend format validation
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest(new { exists = false, message = "Email is required." });

            if (!System.Text.RegularExpressions.Regex.IsMatch(email,
                @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
                return BadRequest(new { exists = false, message = "Invalid email format." });

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_CheckEmailExists", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var exists = Convert.ToInt32(reader["EmailExists"]) == 1;
                    var message = reader["Message"].ToString();
                    return Ok(new { exists, message });
                }

                return Ok(new { exists = false, message = "Email not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/User
        // Insert new user
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertUser([FromBody] UserInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_InsertUser", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@SarawakID", model.SarawakID);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@HashedPassword", model.HashedPassword);
                cmd.Parameters.AddWithValue("@FullName", model.FullName);
                cmd.Parameters.AddWithValue("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyID", (object?)model.CompanyID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", model.IsActive);
                cmd.Parameters.AddWithValue("@ThemeID", (object?)model.ThemeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LanguageID", (object?)model.LanguageID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NotificationEnabled", model.NotificationEnabled);
                cmd.Parameters.AddWithValue("@Timezone", (object?)model.Timezone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DepartmentID", (object?)model.DepartmentID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                var newID = new SqlParameter("@NewUserID", SqlDbType.Int)
                { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "User created successfully.", userID = (int)newID.Value });
            }
            catch (SqlException ex) when (ex.Message.Contains("already exists"))
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/User/{id}
        // Update user
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UserUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_UpdateUser", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.Parameters.AddWithValue("@SarawakID", model.SarawakID);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@FullName", model.FullName);
                cmd.Parameters.AddWithValue("@DateOfBirth", (object?)model.DateOfBirth ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyID", (object?)model.CompanyID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", model.IsActive);
                cmd.Parameters.AddWithValue("@ThemeID", (object?)model.ThemeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LanguageID", (object?)model.LanguageID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NotificationEnabled", model.NotificationEnabled);
                cmd.Parameters.AddWithValue("@Timezone", (object?)model.Timezone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DepartmentID", (object?)model.DepartmentID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "User updated successfully." });
            }
            catch (SqlException ex) when (ex.Message.Contains("already exists"))
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/User/{id}/toggle
        // Toggle user active status
        // ─────────────────────────────────────
        [HttpPut("{id}/toggle")]
        public IActionResult ToggleUserActiveStatus(int id, [FromQuery] int? lastModifiedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_ToggleUserActiveStatus", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)lastModifiedBy ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(new { message = "Status toggled.", newStatus = reader["NewStatus"] });

                return NotFound(new { message = $"User ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/User/changepassword
        // Change password
        // ─────────────────────────────────────
        [HttpPut("changepassword")]
        public IActionResult ChangePassword([FromBody] ChangePasswordModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_ChangePassword", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", model.UserID);
                cmd.Parameters.AddWithValue("@OldHashedPassword", model.OldHashedPassword);
                cmd.Parameters.AddWithValue("@NewHashedPassword", model.NewHashedPassword);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var success = Convert.ToInt32(reader["Success"]);
                    return success == 1
                        ? Ok(new { message = reader["Message"].ToString() })
                        : BadRequest(new { message = reader["Message"].ToString() });
                }

                return BadRequest(new { message = "Password change failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/User/resetpassword
        // Reset password (Admin only)
        // ─────────────────────────────────────
        [HttpPut("resetpassword")]
        public IActionResult ResetPassword([FromBody] ResetPasswordModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_ResetPassword", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", model.UserID);
                cmd.Parameters.AddWithValue("@NewHashedPassword", model.NewHashedPassword);
                cmd.Parameters.AddWithValue("@AdminID", model.AdminID);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var success = Convert.ToInt32(reader["Success"]);
                    return success == 1
                        ? Ok(new { message = reader["Message"].ToString() })
                        : BadRequest(new { message = reader["Message"].ToString() });
                }

                return BadRequest(new { message = "Password reset failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/User/{id}/roles/{roleId}
        // Assign role to user
        // ─────────────────────────────────────
        [HttpPost("{id}/roles/{roleId}")]
        public IActionResult AssignRole(int id, int roleId, [FromQuery] int? createdBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_AssignRoleToUser", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)createdBy ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var success = Convert.ToInt32(reader["Success"]);
                    return success == 1
                        ? Ok(new { message = reader["Message"].ToString() })
                        : BadRequest(new { message = reader["Message"].ToString() });
                }

                return BadRequest(new { message = "Role assignment failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/User/{id}/roles/{roleId}
        // Remove role from user
        // ─────────────────────────────────────
        [HttpDelete("{id}/roles/{roleId}")]
        public IActionResult RemoveRole(int id, int roleId, [FromQuery] int? lastModifiedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_RemoveRoleFromUser", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)lastModifiedBy ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(new { message = reader["Message"].ToString() });

                return BadRequest(new { message = "Role removal failed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/User/{id}
        // Soft delete user
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_DeleteUser", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "User deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER — Map reader to model
        // ─────────────────────────────────────
        private static UserModel MapUser(SqlDataReader reader)
        {
            return new UserModel
            {
                UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : 0,
                SarawakID = reader["SarawakID"]?.ToString() ?? string.Empty,
                Email = reader["Email"]?.ToString() ?? string.Empty,
                FullName = reader["FullName"]?.ToString() ?? string.Empty,
                DateOfBirth = reader["DateOfBirth"] != DBNull.Value ? Convert.ToDateTime(reader["DateOfBirth"]) : null,
                CompanyID = reader["CompanyID"] != DBNull.Value ? Convert.ToInt32(reader["CompanyID"]) : null,
                IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]),
                ThemeID = reader["ThemeID"] != DBNull.Value ? Convert.ToInt32(reader["ThemeID"]) : null,
                LanguageID = reader["LanguageID"] != DBNull.Value ? Convert.ToInt32(reader["LanguageID"]) : null,
                NotificationEnabled = reader["NotificationEnabled"] != DBNull.Value && Convert.ToBoolean(reader["NotificationEnabled"]),
                Timezone = reader["Timezone"]?.ToString(),
                DepartmentID = reader["DepartmentID"] != DBNull.Value ? Convert.ToInt32(reader["DepartmentID"]) : null,
                LastLoginDate = reader["LastLoginDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastLoginDate"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null
            };
        }
    }
}