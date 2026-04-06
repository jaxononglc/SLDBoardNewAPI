// =============================================
// NOTIFICATIONS CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AnotherSLDBoard.Services;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController(IConfiguration configuration, AuditService audit) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class NotificationModel
        {
            public int NotificationID { get; set; }
            public int UserID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public int? TypeID { get; set; }
            public string? TypeName { get; set; }
            public int? CommonID { get; set; }
            public bool IsRead { get; set; }
            public DateTime? ReadDate { get; set; }
            public bool DelInd { get; set; }
            public DateTime? CreatedDate { get; set; }
        }

        public class NotificationInsertModel
        {
            public int UserID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public int? TypeID { get; set; }
            public int? CommonID { get; set; }
            public int? CreatedBy { get; set; }
        }

        // ─────────────────────────────────────
        // ENDPOINTS
        // ─────────────────────────────────────

        // GET: api/Notifications/by-user/{userId}
        [HttpGet("by-user/{userId}")]
        public IActionResult GetByUser(int userId)
        {
            var list = new List<NotificationModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(@"
                    SELECT n.*, t.TypeName 
                    FROM T_Notifications n
                    LEFT JOIN T_NotificationTypes t ON n.TypeID = t.TypeID
                    WHERE n.UserID = @UserID AND n.DelInd = 0
                    ORDER BY n.CreatedDate DESC", conn);

                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(Map(reader));
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Notifications/unread-count/{userId}
        [HttpGet("unread-count/{userId}")]
        public IActionResult GetUnreadCount(int userId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM T_Notifications WHERE UserID = @UserID AND IsRead = 0 AND DelInd = 0", conn);

                cmd.Parameters.AddWithValue("@UserID", userId);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return Ok(new { userId, unreadCount = count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/Notifications
        [HttpPost]
        public IActionResult Create([FromBody] NotificationInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_Notifications (UserID, Title, Message, TypeID, CommonID, IsRead, DelInd, CreatedDate)
                    VALUES (@UserID, @Title, @Message, @TypeID, @CommonID, 0, 0, GETDATE());
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@UserID", model.UserID);
                cmd.Parameters.AddWithValue("@Title", model.Title);
                cmd.Parameters.AddWithValue("@Message", model.Message);
                cmd.Parameters.AddWithValue("@TypeID", (object?)model.TypeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CommonID", (object?)model.CommonID ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                audit.Log(conn, "T_Notifications", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Notification created successfully.", notificationID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Notifications/mark-read/{id}
        [HttpPut("mark-read/{id}")]
        public IActionResult MarkAsRead(int id, [FromQuery] int? updatedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    UPDATE T_Notifications 
                    SET IsRead = 1, ReadDate = GETDATE()
                    WHERE NotificationID = @ID AND DelInd = 0", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                    return NotFound(new { message = "Notification not found." });

                audit.Log(conn, "T_Notifications", id, "UPDATE", updatedBy, "IsRead", "0", "1");
                return Ok(new { message = "Notification marked as read." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Notifications/mark-all-read/{userId}
        [HttpPut("mark-all-read/{userId}")]
        public IActionResult MarkAllAsRead(int userId, [FromQuery] int? updatedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    UPDATE T_Notifications 
                    SET IsRead = 1, ReadDate = GETDATE()
                    WHERE UserID = @UserID AND IsRead = 0 AND DelInd = 0", conn);

                cmd.Parameters.AddWithValue("@UserID", userId);
                int rows = cmd.ExecuteNonQuery();

                audit.Log(conn, "T_Notifications", userId, "UPDATE", updatedBy, "IsRead", "0", "1");
                return Ok(new { message = $"{rows} notification(s) marked as read." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/Notifications/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "UPDATE T_Notifications SET DelInd = 1 WHERE NotificationID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                    return NotFound(new { message = "Notification not found." });

                audit.Log(conn, "T_Notifications", id, "DELETE", deletedBy);
                return Ok(new { message = "Notification deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────

        private static NotificationModel Map(SqlDataReader r) => new()
        {
            NotificationID = r["NotificationID"] != DBNull.Value ? Convert.ToInt32(r["NotificationID"]) : 0,
            UserID = r["UserID"] != DBNull.Value ? Convert.ToInt32(r["UserID"]) : 0,
            Title = r["Title"]?.ToString() ?? string.Empty,
            Message = r["Message"]?.ToString() ?? string.Empty,
            TypeID = r["TypeID"] != DBNull.Value ? Convert.ToInt32(r["TypeID"]) : null,
            TypeName = r["TypeName"]?.ToString(),
            CommonID = r["CommonID"] != DBNull.Value ? Convert.ToInt32(r["CommonID"]) : null,
            IsRead = r["IsRead"] != DBNull.Value && Convert.ToBoolean(r["IsRead"]),
            ReadDate = r["ReadDate"] != DBNull.Value ? Convert.ToDateTime(r["ReadDate"]) : null,
            DelInd = r["DelInd"] != DBNull.Value && Convert.ToBoolean(r["DelInd"]),
            CreatedDate = r["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(r["CreatedDate"]) : null,
        };
    }
}