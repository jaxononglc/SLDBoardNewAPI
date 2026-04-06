using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentTypeController(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class CommentTypeModel
        {
            public int TypeID { get; set; }
            public string TypeName { get; set; } = string.Empty;
            public bool DelInd { get; set; }
            public DateTime? CreatedDate { get; set; }
        }

        public class CommentTypeInsertModel
        {
            public string TypeName { get; set; } = string.Empty;
        }

        public class CommentTypeUpdateModel : CommentTypeInsertModel
        {
            public int TypeID { get; set; }
        }

        // ─────────────────────────────────────
        // AUDIT HELPER
        // ─────────────────────────────────────
        private void WriteAuditLog(SqlConnection conn, string tableName, int recordID, string action, string? fieldName = null, string? oldValue = null, string? newValue = null)
        {
            var ipAddress = httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
            var sessionID = httpContextAccessor.HttpContext?.Request.Headers["X-Session-ID"].ToString();

            using var cmd = new SqlCommand(@"
                INSERT INTO T_AuditLogs 
                    (TableName, RecordID, Action, FieldName, OldValue, NewValue, ChangedDate, IPAddress, SessionID)
                VALUES 
                    (@TableName, @RecordID, @Action, @FieldName, @OldValue, @NewValue, GETUTCDATE(), @IPAddress, @SessionID)",
                conn);

            cmd.Parameters.AddWithValue("@TableName", tableName);
            cmd.Parameters.AddWithValue("@RecordID", recordID);
            cmd.Parameters.AddWithValue("@Action", action);
            cmd.Parameters.AddWithValue("@FieldName", (object?)fieldName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldValue", (object?)oldValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewValue", (object?)newValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IPAddress", (object?)ipAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SessionID", (object?)sessionID ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        // ─────────────────────────────────────
        // GET: api/CommentType
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllCommentTypes()
        {
            var types = new List<CommentTypeModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllCommentTypes", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    types.Add(MapCommentType(reader));

                return Ok(types);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/CommentType
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertCommentType([FromBody] CommentTypeInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("usp_InsertCommentType", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TypeName", model.TypeName);

                var newID = new SqlParameter("@NewTypeID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                cmd.ExecuteNonQuery();
                int typeID = (int)newID.Value;

                WriteAuditLog(conn, "T_CommentTypes", typeID, "INSERT");

                return Ok(new { message = "Comment Type created successfully.", typeID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/CommentType/{id}
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateCommentType(int id, [FromBody] CommentTypeUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                CommentTypeModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_CommentTypes WHERE TypeID = @TypeID AND DelInd = 0", conn))
                {
                    getCmd.Parameters.AddWithValue("@TypeID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = MapCommentType(reader);
                }

                if (old == null) return NotFound(new { message = "Type not found." });

                using var cmd = new SqlCommand("usp_UpdateCommentType", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TypeID", id);
                cmd.Parameters.AddWithValue("@TypeName", model.TypeName);

                cmd.ExecuteNonQuery();

                if (old.TypeName != model.TypeName)
                {
                    WriteAuditLog(conn, "T_CommentTypes", id, "UPDATE", "TypeName", old.TypeName, model.TypeName);
                }

                return Ok(new { message = "Comment Type updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/CommentType/{id}
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteCommentType(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("usp_DeleteCommentType", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TypeID", id);
                cmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_CommentTypes", id, "DELETE");

                return Ok(new { message = "Comment Type deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        private static CommentTypeModel MapCommentType(SqlDataReader reader)
        {
            return new CommentTypeModel
            {
                TypeID = reader["TypeID"] != DBNull.Value ? Convert.ToInt32(reader["TypeID"]) : 0,
                TypeName = reader["TypeName"]?.ToString() ?? string.Empty,
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
            };
        }
    }
}