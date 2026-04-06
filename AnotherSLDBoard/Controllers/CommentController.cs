using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class CommentModel
        {
            public int CommentID { get; set; }
            public string CommentText { get; set; } = string.Empty;
            public int? UserID { get; set; }
            public int? TypeID { get; set; }
            public int? CommonID { get; set; }
            public int? ParentCommentID { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class CommentInsertModel
        {
            public string CommentText { get; set; } = string.Empty;
            public int? UserID { get; set; }
            public int? TypeID { get; set; }
            public int? CommonID { get; set; }
            public int? ParentCommentID { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class CommentUpdateModel : CommentInsertModel
        {
            public int CommentID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class TaskCommentModel
        {
            public int CommentID { get; set; }
            public string Body { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; }
            public List<TaskAttachmentModel> Attachments { get; set; } = [];
        }

        public class TaskAttachmentModel
        {
            public int AttachmentID { get; set; }
            public string FileName { get; set; } = string.Empty;
            public string AttachmentURL { get; set; } = string.Empty;
            public string? FileType { get; set; }
            public int? FileSize { get; set; }
            public int? CommentID { get; set; }
        }

        // ─────────────────────────────────────
        // AUDIT HELPER
        // ─────────────────────────────────────
        private void WriteAuditLog(
            SqlConnection conn,
            string tableName,
            int recordID,
            string action,
            int? changedBy,
            string? fieldName = null,
            string? oldValue = null,
            string? newValue = null)
        {
            var ipAddress = httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            var sessionID = httpContextAccessor.HttpContext?.Request.Headers["X-Session-ID"].ToString();

            using var cmd = new SqlCommand(@"
                INSERT INTO T_AuditLogs 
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
        // GET: api/Comment
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllComments()
        {
            var comments = new List<CommentModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllComments", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    comments.Add(MapComment(reader));

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Comment/{id}               ← New
        // ─────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetCommentByID(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(
                    "SELECT * FROM T_Comments WHERE CommentID = @CommentID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@CommentID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(MapComment(reader));

                return NotFound(new { message = $"Comment ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Comment/common/{commonId}  ← New
        // Get all comments for a Project/Task/Milestone
        // ─────────────────────────────────────
        [HttpGet("common/{commonId}")]
        public IActionResult GetCommentsByCommonID(int commonId, [FromQuery] int? typeId)
        {
            var comments = new List<CommentModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);

                var sql = "SELECT * FROM T_Comments WHERE CommonID = @CommonID AND DelInd = 0";
                if (typeId.HasValue) sql += " AND TypeID = @TypeID";
                sql += " ORDER BY CreatedDate ASC";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@CommonID", commonId);
                if (typeId.HasValue) cmd.Parameters.AddWithValue("@TypeID", typeId.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    comments.Add(MapComment(reader));

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Comment/{id}/attachments
        // ─────────────────────────────────────
        [HttpGet("{id}/attachments")]
        public IActionResult GetCommentWithAttachments(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                CommentModel? comment = null;
                using (var cmd = new SqlCommand(
                    "SELECT * FROM T_Comments WHERE CommentID = @CommentID AND DelInd = 0", conn))
                {
                    cmd.Parameters.AddWithValue("@CommentID", id);
                    using var reader = cmd.ExecuteReader();
                    if (reader.Read()) comment = MapComment(reader);
                }

                if (comment == null) return NotFound(new { message = "Comment not found." });

                var attachments = new List<object>();
                using (var cmd = new SqlCommand(
                    "SELECT AttachmentID, FileName, AttachmentURL, FileType, FileSize FROM T_Attachments WHERE CommentID = @CommentID AND DelInd = 0", conn))
                {
                    cmd.Parameters.AddWithValue("@CommentID", id);
                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        attachments.Add(new
                        {
                            AttachmentID = (int)reader["AttachmentID"],
                            FileName = reader["FileName"].ToString(),
                            AttachmentURL = reader["AttachmentURL"].ToString(),
                            FileType = reader["FileType"]?.ToString(),
                            FileSize = reader["FileSize"] != DBNull.Value ? (int)reader["FileSize"] : (int?)null
                        });
                    }
                }

                return Ok(new { comment, attachments });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/Comment
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertComment([FromBody] CommentInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("usp_InsertComment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CommentText", model.CommentText);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TypeID", (object?)model.TypeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CommonID", (object?)model.CommonID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentCommentID", (object?)model.ParentCommentID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                var newID = new SqlParameter("@NewCommentID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                cmd.ExecuteNonQuery();
                int commentID = (int)newID.Value;

                WriteAuditLog(conn, "T_Comments", commentID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Comment created successfully.", commentID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/Comment/{id}
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateComment(int id, [FromBody] CommentUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                CommentModel? old = null;
                using (var getCmd = new SqlCommand(
                    "SELECT * FROM T_Comments WHERE CommentID = @CommentID AND DelInd = 0", conn))
                {
                    getCmd.Parameters.AddWithValue("@CommentID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = MapComment(reader);
                }

                if (old == null) return NotFound(new { message = "Comment not found." });

                using var cmd = new SqlCommand("usp_UpdateComment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CommentID", id);
                cmd.Parameters.AddWithValue("@CommentText", model.CommentText);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TypeID", (object?)model.TypeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CommonID", (object?)model.CommonID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentCommentID", (object?)model.ParentCommentID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("CommentText",     old.CommentText,                  model.CommentText),
                    ("UserID",          old.UserID?.ToString(),           model.UserID?.ToString()),
                    ("TypeID",          old.TypeID?.ToString(),           model.TypeID?.ToString()),
                    ("CommonID",        old.CommonID?.ToString(),         model.CommonID?.ToString()),
                    ("ParentCommentID", old.ParentCommentID?.ToString(),  model.ParentCommentID?.ToString())
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_Comments", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);

                return Ok(new { message = "Comment updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/Comment/{id}
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteComment(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("usp_DeleteComment", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CommentID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                // Soft-delete linked attachments
                using var attachCmd = new SqlCommand(
                    "UPDATE T_Attachments SET DelInd = 1 WHERE CommentID = @CommentID", conn);
                attachCmd.Parameters.AddWithValue("@CommentID", id);
                attachCmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_Comments", id, "DELETE", deletedBy);

                return Ok(new { message = "Comment and its attachments deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER
        // ─────────────────────────────────────
        private static CommentModel MapComment(SqlDataReader reader)
        {
            return new CommentModel
            {
                CommentID = reader["CommentID"] != DBNull.Value ? Convert.ToInt32(reader["CommentID"]) : 0,
                CommentText = reader["CommentText"]?.ToString() ?? string.Empty,
                UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : null,
                TypeID = reader["TypeID"] != DBNull.Value ? Convert.ToInt32(reader["TypeID"]) : null,
                CommonID = reader["CommonID"] != DBNull.Value ? Convert.ToInt32(reader["CommonID"]) : null,
                ParentCommentID = reader["ParentCommentID"] != DBNull.Value ? Convert.ToInt32(reader["ParentCommentID"]) : null,
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }
    }
}