// =============================================
// NOTIFICATION TYPES CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AnotherSLDBoard.Services;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationTypeController(IConfiguration configuration, AuditService audit) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class NotificationTypeModel
        {
            public int TypeID { get; set; }
            public string TypeName { get; set; } = string.Empty;
            public bool DelInd { get; set; }
            public DateTime? CreatedDate { get; set; }
        }

        public class NotificationTypeInsertModel
        {
            public string TypeName { get; set; } = string.Empty;
            public int? CreatedBy { get; set; }
        }

        public class NotificationTypeUpdateModel
        {
            public string TypeName { get; set; } = string.Empty;
            public int? UpdatedBy { get; set; }
        }

        // ─────────────────────────────────────
        // ENDPOINTS
        // ─────────────────────────────────────

        // GET: api/NotificationTypes
        [HttpGet]
        public IActionResult GetAll()
        {
            var types = new List<NotificationTypeModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_NotificationTypes WHERE DelInd = 0 ORDER BY TypeName", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    types.Add(Map(reader));
                return Ok(types);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/NotificationTypes/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_NotificationTypes WHERE TypeID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(Map(reader));
                return NotFound(new { message = "Notification type not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/NotificationTypes
        [HttpPost]
        public IActionResult Insert([FromBody] NotificationTypeInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_NotificationTypes (TypeName, DelInd, CreatedDate)
                    VALUES (@TypeName, 0, GETDATE());
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@TypeName", model.TypeName);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                audit.Log(conn, "T_NotificationTypes", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Notification type created successfully.", typeID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/NotificationTypes/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] NotificationTypeUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                NotificationTypeModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_NotificationTypes WHERE TypeID = @ID AND DelInd = 0", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = Map(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Notification type not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_NotificationTypes 
                    SET TypeName = @TypeName
                    WHERE TypeID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@TypeName", model.TypeName);
                cmd.ExecuteNonQuery();

                if (old.TypeName != model.TypeName)
                    audit.Log(conn, "T_NotificationTypes", id, "UPDATE", model.UpdatedBy, "TypeName", old.TypeName, model.TypeName);

                return Ok(new { message = "Notification type updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/NotificationTypes/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(
                    "UPDATE T_NotificationTypes SET DelInd = 1 WHERE TypeID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                    return NotFound(new { message = "Notification type not found." });

                audit.Log(conn, "T_NotificationTypes", id, "DELETE", deletedBy);
                return Ok(new { message = "Notification type deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────

        private static NotificationTypeModel Map(SqlDataReader r) => new()
        {
            TypeID = r["TypeID"] != DBNull.Value ? Convert.ToInt32(r["TypeID"]) : 0,
            TypeName = r["TypeName"]?.ToString() ?? string.Empty,
            DelInd = r["DelInd"] != DBNull.Value && Convert.ToBoolean(r["DelInd"]),
            CreatedDate = r["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(r["CreatedDate"]) : null,
        };
    }
}