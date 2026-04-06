// Controllers/AuditLogController.cs
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    // ─── Models ───────────────────────────────────────────────────────────────

    public class AuditLog
    {
        public int AuditLogID { get; set; }
        public string TableName { get; set; } = string.Empty;  // ← fix
        public int RecordID { get; set; }
        public string Action { get; set; } = string.Empty;     // ← fix
        public string? FieldName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public int ChangedBy { get; set; }
        public DateTime? ChangedDate { get; set; }             // ← fix
        public string? IPAddress { get; set; }
        public string? SessionID { get; set; }
        public string? Remarks { get; set; }
    }

    public class LoginAudit
    {
        public int LoginAuditID { get; set; }
        public int UserID { get; set; }
        public string Action { get; set; } = string.Empty;     // ← fix
        public string? IPAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime? AttemptDate { get; set; }             // ← fix
        public bool IsSuccess { get; set; }
    }

    // ─── AuditLog Controller ──────────────────────────────────────────────────

    [ApiController]
    [Route("api/[controller]")]
    public class AuditLogController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // GET: api/auditlog
        [HttpGet]
        public IActionResult GetAll([FromQuery] string? tableName, [FromQuery] int? recordID, [FromQuery] int? changedBy)
        {
            var logs = new List<AuditLog>();
            try
            {
                var sql = "SELECT * FROM T_AuditLogs WHERE 1=1";
                var conditions = new List<string>();

                if (!string.IsNullOrEmpty(tableName)) conditions.Add("TableName = @TableName");
                if (recordID.HasValue) conditions.Add("RecordID = @RecordID");
                if (changedBy.HasValue) conditions.Add("ChangedBy = @ChangedBy");
                if (conditions.Any()) sql += " AND " + string.Join(" AND ", conditions);
                sql += " ORDER BY ChangedDate DESC";

                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(tableName)) cmd.Parameters.AddWithValue("@TableName", tableName);
                if (recordID.HasValue) cmd.Parameters.AddWithValue("@RecordID", recordID);
                if (changedBy.HasValue) cmd.Parameters.AddWithValue("@ChangedBy", changedBy);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    logs.Add(MapAuditLog(reader));

                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/auditlog/5
        [HttpGet("{id}")]
        public IActionResult GetByID(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_AuditLogs WHERE AuditLogID = @AuditLogID", conn);
                cmd.Parameters.AddWithValue("@AuditLogID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                    return NotFound(new { message = "Audit log not found." });

                return Ok(MapAuditLog(reader));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/auditlog
        [HttpPost]
        public IActionResult Create([FromBody] AuditLog model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(@"
            INSERT INTO T_AuditLogs 
                (TableName, RecordID, Action, FieldName, OldValue, NewValue, 
                 ChangedBy, ChangedDate, IPAddress, SessionID, Remarks)
            VALUES 
                (@TableName, @RecordID, @Action, @FieldName, @OldValue, @NewValue,
                 @ChangedBy, GETDATE(), @IPAddress, @SessionID, @Remarks)", conn);

                cmd.Parameters.AddWithValue("@TableName", model.TableName);
                cmd.Parameters.AddWithValue("@RecordID", model.RecordID);
                cmd.Parameters.AddWithValue("@Action", model.Action);
                cmd.Parameters.AddWithValue("@FieldName", (object?)model.FieldName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OldValue", (object?)model.OldValue ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NewValue", (object?)model.NewValue ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ChangedBy", model.ChangedBy);
                cmd.Parameters.AddWithValue("@IPAddress", (object?)model.IPAddress ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SessionID", (object?)model.SessionID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Audit log created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER — Map reader to model
        // ─────────────────────────────────────
        private static AuditLog MapAuditLog(SqlDataReader reader)
        {
            return new AuditLog
            {
                AuditLogID = Convert.ToInt32(reader["AuditLogID"]),
                TableName = reader["TableName"]?.ToString() ?? string.Empty,
                RecordID = Convert.ToInt32(reader["RecordID"]),
                Action = reader["Action"]?.ToString() ?? string.Empty,
                FieldName = reader["FieldName"]?.ToString(),
                OldValue = reader["OldValue"]?.ToString(),
                NewValue = reader["NewValue"]?.ToString(),
                ChangedBy = Convert.ToInt32(reader["ChangedBy"]),
                ChangedDate = reader["ChangedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ChangedDate"]) : null,
                IPAddress = reader["IPAddress"]?.ToString(),
                SessionID = reader["SessionID"]?.ToString(),
                Remarks = reader["Remarks"]?.ToString()
            };
        }
    }
}