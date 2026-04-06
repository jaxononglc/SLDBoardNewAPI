using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskAssigneeController(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class TaskAssigneeModel
        {
            public int TaskAssigneeID { get; set; }
            public int? TaskID { get; set; }
            public int? UserID { get; set; }
            public bool IsLead { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class TaskAssigneeInsertModel
        {
            public int? TaskID { get; set; }
            public int? UserID { get; set; }
            public bool IsLead { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class TaskAssigneeUpdateModel : TaskAssigneeInsertModel
        {
            public int TaskAssigneeID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // AUDIT HELPER
        // ─────────────────────────────────────
        private void WriteAuditLog(SqlConnection conn, string tableName, int recordID, string action, int? changedBy, string? fieldName = null, string? oldValue = null, string? newValue = null)
        {
            var ipAddress = httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            var sessionID = httpContextAccessor.HttpContext?.Request.Headers["X-Session-ID"].ToString();

            using var cmd = new SqlCommand(@"
                INSERT INTO L_AuditLogs 
                    (TableName, RecordID, Action, FieldName, OldValue, NewValue, ChangedBy, ChangedDate, IPAddress, SessionID)
                VALUES 
                    (@TableName, @RecordID, @Action, @FieldName, @OldValue, @NewValue, @ChangedBy, GETUTCDATE(), @IPAddress, @SessionID)",
                conn);

            cmd.Parameters.AddWithValue("@TableName", tableName);
            cmd.Parameters.AddWithValue("@RecordID", recordID);
            cmd.Parameters.AddWithValue("@Action", action);
            cmd.Parameters.AddWithValue("@FieldName", (object?)fieldName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldValue", (object?)oldValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewValue", (object?)newValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ChangedBy", (object?)changedBy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IPAddress", (object?)ipAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SessionID", (object?)sessionID ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        // ─────────────────────────────────────
        // HELPER METHOD TO GET CURRENT USER ID
        // ─────────────────────────────────────
        private int? GetCurrentUserId()
        {
            // Try to get user ID from claims
            var userIdClaim = User.FindFirst("UserId") ??
                              User.FindFirst(ClaimTypes.NameIdentifier) ??
                              User.FindFirst(ClaimTypes.Sid);

            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                return userId;

            // Alternative: get from header if you're passing it that way
            if (httpContextAccessor.HttpContext?.Request.Headers.TryGetValue("X-User-ID", out var headerValue) == true)
            {
                if (int.TryParse(headerValue, out int userIdFromHeader))
                    return userIdFromHeader;
            }

            return null;
        }

        // ─────────────────────────────────────
        // GET: api/TaskAssignee
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllTaskAssignees()
        {
            var list = new List<TaskAssigneeModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllTaskAssignees", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(MapTaskAssignee(reader));

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/TaskAssignee/{id}
        // ─────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetTaskAssigneeById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_TaskAssignees WHERE TaskAssigneeID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var assignee = MapTaskAssignee(reader);
                    return Ok(assignee);
                }

                return NotFound(new { message = "Assignee record not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/TaskAssignee
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertTaskAssignee([FromBody] TaskAssigneeInsertModel model)
        {
            try
            {
                // Get current user ID if not provided in model
                int? createdBy = model.CreatedBy ?? GetCurrentUserId();

                if (!createdBy.HasValue)
                    return BadRequest(new { message = "CreatedBy is required. Please provide user ID or ensure authentication is set up." });

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("usp_InsertTaskAssignee", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TaskID", (object?)model.TaskID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsLead", model.IsLead);
                cmd.Parameters.AddWithValue("@CreatedBy", createdBy.Value);

                var newID = new SqlParameter("@NewTaskAssigneeID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                cmd.ExecuteNonQuery();
                int assigneeID = (int)newID.Value;

                WriteAuditLog(conn, "T_TaskAssignees", assigneeID, "INSERT", createdBy.Value);

                return Ok(new { message = "Task assignee added successfully.", assigneeID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/TaskAssignee/{id}
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateTaskAssignee(int id, [FromBody] TaskAssigneeUpdateModel model)
        {
            try
            {
                // Get current user ID if not provided in model
                int? lastModifiedBy = model.LastModifiedBy ?? GetCurrentUserId();

                if (!lastModifiedBy.HasValue)
                    return BadRequest(new { message = "LastModifiedBy is required. Please provide user ID or ensure authentication is set up." });

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                TaskAssigneeModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_TaskAssignees WHERE TaskAssigneeID = @ID AND DelInd = 0", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = MapTaskAssignee(reader);
                }

                if (old == null) return NotFound(new { message = "Assignee record not found." });

                using var cmd = new SqlCommand("usp_UpdateTaskAssignee", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TaskAssigneeID", id);
                cmd.Parameters.AddWithValue("@TaskID", (object?)model.TaskID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsLead", model.IsLead);
                cmd.Parameters.AddWithValue("@LastModifiedBy", lastModifiedBy.Value);

                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("TaskID",  old.TaskID?.ToString(),  model.TaskID?.ToString()),
                    ("UserID",  old.UserID?.ToString(),  model.UserID?.ToString()),
                    ("IsLead",  old.IsLead.ToString(),   model.IsLead.ToString())
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                {
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_TaskAssignees", id, "UPDATE", lastModifiedBy.Value, fieldName, oldVal, newVal);
                }

                return Ok(new { message = "Task assignee updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/TaskAssignee/{id}
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteTaskAssignee(int id)
        {
            try
            {
                // Get current user ID automatically from authentication
                int? deletedBy = GetCurrentUserId();

                if (!deletedBy.HasValue)
                    return Unauthorized(new { message = "User not authenticated. Please log in to perform this action." });

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // Verify the record exists and is not already deleted
                TaskAssigneeModel? existing = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_TaskAssignees WHERE TaskAssigneeID = @ID AND DelInd = 0", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) existing = MapTaskAssignee(reader);
                }

                if (existing == null)
                    return NotFound(new { message = "Assignee record not found or already deleted." });

                using var cmd = new SqlCommand("usp_DeleteTaskAssignee", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TaskAssigneeID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", deletedBy.Value);
                cmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_TaskAssignees", id, "DELETE", deletedBy.Value);

                return Ok(new { message = "Assignee removed successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // SOFT DELETE: api/TaskAssignee/{id}/soft
        // ─────────────────────────────────────
        [HttpDelete("{id}/soft")]
        public IActionResult SoftDeleteTaskAssignee(int id)
        {
            try
            {
                int? deletedBy = GetCurrentUserId();

                if (!deletedBy.HasValue)
                    return Unauthorized(new { message = "User not authenticated." });

                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    UPDATE T_TaskAssignees 
                    SET DelInd = 1, 
                        LastModifiedBy = @DeletedBy, 
                        LastModifiedDate = GETUTCDATE()
                    WHERE TaskAssigneeID = @ID AND DelInd = 0", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", deletedBy.Value);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected == 0)
                    return NotFound(new { message = "Assignee record not found or already deleted." });

                WriteAuditLog(conn, "T_TaskAssignees", id, "SOFT_DELETE", deletedBy.Value);

                return Ok(new { message = "Assignee soft deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        private static TaskAssigneeModel MapTaskAssignee(SqlDataReader reader)
        {
            return new TaskAssigneeModel
            {
                TaskAssigneeID = reader["TaskAssigneeID"] != DBNull.Value ? Convert.ToInt32(reader["TaskAssigneeID"]) : 0,
                TaskID = reader["TaskID"] != DBNull.Value ? Convert.ToInt32(reader["TaskID"]) : null,
                UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : null,
                IsLead = reader["IsLead"] != DBNull.Value && Convert.ToBoolean(reader["IsLead"]),
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }
    }
}