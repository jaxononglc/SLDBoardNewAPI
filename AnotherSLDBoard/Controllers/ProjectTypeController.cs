// =============================================
// PROJECT TYPE CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectTypeController(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class ProjectTypeModel
        {
            public int ProjectTypeID { get; set; }
            public string ProjectTypeName { get; set; } = string.Empty;
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime LastModifiedDate { get; set; }
        }

        public class ProjectTypeInsertModel
        {
            public string ProjectTypeName { get; set; } = string.Empty;
            public int? CreatedBy { get; set; }
        }

        public class ProjectTypeUpdateModel
        {
            public int ProjectTypeID { get; set; }
            public string ProjectTypeName { get; set; } = string.Empty;
            public int? LastModifiedBy { get; set; }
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
        // GET: api/ProjectType
        // Get all project types (non-deleted)
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllProjectTypes()
        {
            var projectTypes = new List<ProjectTypeModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectType WHERE DelInd = 0 ORDER BY ProjectTypeName", conn);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    projectTypes.Add(MapProjectType(reader));

                return Ok(projectTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/ProjectType/{id}
        // Get project type by ID
        // ─────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetProjectTypeById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectType WHERE ProjectTypeID = @ProjectTypeID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ProjectTypeID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Ok(MapProjectType(reader));
                }

                return NotFound(new { message = "Project type not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/ProjectType/available
        // Get all available project types (for dropdowns)
        // ─────────────────────────────────────
        [HttpGet("available")]
        public IActionResult GetAvailableProjectTypes()
        {
            try
            {
                var projectTypes = new List<object>();
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT ProjectTypeID, ProjectTypeName FROM T_ProjectType WHERE DelInd = 0 ORDER BY ProjectTypeName", conn);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    projectTypes.Add(new
                    {
                        id = reader["ProjectTypeID"],
                        name = reader["ProjectTypeName"]
                    });
                }

                return Ok(projectTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER — Map reader to model
        // ─────────────────────────────────────
        private static ProjectTypeModel MapProjectType(SqlDataReader reader)
        {
            return new ProjectTypeModel
            {
                ProjectTypeID = reader["ProjectTypeID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectTypeID"]) : 0,
                ProjectTypeName = reader["ProjectTypeName"]?.ToString() ?? string.Empty,
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : DateTime.MinValue,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : DateTime.MinValue,
            };
        }
    }
}