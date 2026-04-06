// =============================================
// PROJECT CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectController(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class ProjectModel
        {
            public int ProjectID { get; set; }
            public string ProjectName { get; set; } = string.Empty;
            public string? ProjectDescription { get; set; }
            public int? ProjectTypeID { get; set; }
            public int? ParentProjectID { get; set; }
            public int? UserID { get; set; }
            public int? DistrictID { get; set; }
            public int? ManagerID { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? Deadline { get; set; }
            public DateTime? CompletionDate { get; set; }
            public decimal? ProjectBudget { get; set; }
            public int? PriorityID { get; set; }
            public int? StatusID { get; set; }
            public DateTime? LastSync { get; set; }
            public string? Location { get; set; }
            public string? UniqueIdentifier { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class ProjectInsertModel
        {
            public string ProjectName { get; set; } = string.Empty;
            public string? ProjectDescription { get; set; }
            public int? ProjectTypeID { get; set; }
            public int? ParentProjectID { get; set; }
            public int? UserID { get; set; }
            public int? DistrictID { get; set; }
            public int? ManagerID { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? Deadline { get; set; }
            public DateTime? CompletionDate { get; set; }
            public decimal? ProjectBudget { get; set; }
            public int? PriorityID { get; set; }
            public int? StatusID { get; set; }
            public string? Location { get; set; }
            public string? UniqueIdentifier { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class ProjectUpdateModel : ProjectInsertModel
        {
            public int ProjectID { get; set; }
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
        // GET: api/Project
        // Get all projects
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllProjects()
        {
            var projects = new List<ProjectModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllProjects", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    projects.Add(MapProject(reader));

                return Ok(projects);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/Project
        // Insert new project
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertProject([FromBody] ProjectInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // ── Insert project ──
                using var cmd = new SqlCommand("usp_InsertProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjectName", model.ProjectName);
                cmd.Parameters.AddWithValue("@ProjectDescription", (object?)model.ProjectDescription ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectTypeID", (object?)model.ProjectTypeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentProjectID", (object?)model.ParentProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DistrictID", (object?)model.DistrictID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ManagerID", (object?)model.ManagerID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", (object?)model.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Deadline", (object?)model.Deadline ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CompletionDate", (object?)model.CompletionDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectBudget", (object?)model.ProjectBudget ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PriorityID", (object?)model.PriorityID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object?)model.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UniqueIdentifier", (object?)model.UniqueIdentifier ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                var newID = new SqlParameter("@NewProjectID", SqlDbType.Int)
                { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                cmd.ExecuteNonQuery();
                int projectID = (int)newID.Value;

                // ── Audit log ──
                WriteAuditLog(conn, "T_Projects", projectID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Project created successfully.", projectID });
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
        // PUT: api/Project/{id}
        // Update project
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateProject(int id, [FromBody] ProjectUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // ── Fetch old record first for diffing ──
                ProjectModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_Projects WHERE ProjectID = @ProjectID AND DelInd = 0", conn))
                {
                    getCmd.Parameters.AddWithValue("@ProjectID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read())
                        old = MapProject(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Project not found." });

                // ── Update project ──
                using var cmd = new SqlCommand("usp_UpdateProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjectID", id);
                cmd.Parameters.AddWithValue("@ProjectName", model.ProjectName);
                cmd.Parameters.AddWithValue("@ProjectDescription", (object?)model.ProjectDescription ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectTypeID", (object?)model.ProjectTypeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentProjectID", (object?)model.ParentProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DistrictID", (object?)model.DistrictID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ManagerID", (object?)model.ManagerID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", (object?)model.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Deadline", (object?)model.Deadline ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CompletionDate", (object?)model.CompletionDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProjectBudget", (object?)model.ProjectBudget ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PriorityID", (object?)model.PriorityID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object?)model.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UniqueIdentifier", (object?)model.UniqueIdentifier ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                // ── Audit log — one row per changed field ──
                var fields = new[]
                {
                    ("ProjectName",        old.ProjectName,               model.ProjectName),
                    ("ProjectDescription", old.ProjectDescription,        model.ProjectDescription),
                    ("ProjectTypeID",      old.ProjectTypeID?.ToString(), model.ProjectTypeID?.ToString()),
                    ("ParentProjectID",    old.ParentProjectID?.ToString(),model.ParentProjectID?.ToString()),
                    ("UserID",             old.UserID?.ToString(),         model.UserID?.ToString()),
                    ("DistrictID",         old.DistrictID?.ToString(),     model.DistrictID?.ToString()),
                    ("ManagerID",          old.ManagerID?.ToString(),      model.ManagerID?.ToString()),
                    ("StartDate",          old.StartDate?.ToString(),      model.StartDate?.ToString()),
                    ("Deadline",           old.Deadline?.ToString(),       model.Deadline?.ToString()),
                    ("CompletionDate",     old.CompletionDate?.ToString(), model.CompletionDate?.ToString()),
                    ("ProjectBudget",      old.ProjectBudget?.ToString(),  model.ProjectBudget?.ToString()),
                    ("PriorityID",         old.PriorityID?.ToString(),     model.PriorityID?.ToString()),
                    ("StatusID",           old.StatusID?.ToString(),       model.StatusID?.ToString()),
                    ("Location",           old.Location,                   model.Location),
                    ("UniqueIdentifier",   old.UniqueIdentifier,           model.UniqueIdentifier),
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                {
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_Projects", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);
                }

                return Ok(new { message = "Project updated successfully." });
            }
            catch (SqlException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/Project/{id}
        // Soft delete project
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteProject(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // ── Soft delete ──
                using var cmd = new SqlCommand("usp_DeleteProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                // ── Audit log ──
                WriteAuditLog(conn, "T_Projects", id, "DELETE", deletedBy);

                return Ok(new { message = "Project deleted successfully." });
            }
            catch (SqlException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/Project/{id}/restore
        // Restore a soft-deleted project
        // ─────────────────────────────────────
        [HttpPut("{id}/restore")]
        public IActionResult RestoreProject(int id, [FromQuery] int? restoredBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("usp_RestoreProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", id);
                cmd.Parameters.AddWithValue("@RestoredBy", (object?)restoredBy ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                // Audit log
                WriteAuditLog(conn, "T_Projects", id, "RESTORE", restoredBy);

                return Ok(new { message = "Project restored successfully." });
            }
            catch (SqlException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/Project/{id}/hard
        // Physically remove project from database
        // ─────────────────────────────────────
        [HttpDelete("{id}/hard")]
        public IActionResult HardDeleteProject(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // Audit BEFORE delete because once it's gone, the RecordID might be useless 
                // or you want a trail of who killed the record.
                WriteAuditLog(conn, "T_Projects", id, "HARD_DELETE", deletedBy);

                using var cmd = new SqlCommand("usp_HardDeleteProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", id);

                cmd.ExecuteNonQuery();

                return Ok(new { message = "Project permanently removed from database." });
            }
            catch (SqlException ex) when (ex.Number == 547) // Foreign Key Constraint Error
            {
                return BadRequest(new { message = "Cannot hard delete. This project has related records (tasks/milestones) that must be removed first." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Project/deleted
        // Get all soft-deleted projects (Trash)
        // ─────────────────────────────────────
        [HttpGet("deleted")]
        public IActionResult GetDeletedProjects()
        {
            var projects = new List<ProjectModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetDeletedProjects", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    projects.Add(MapProject(reader));
                return Ok(projects);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER — Map reader to model
        // ─────────────────────────────────────
        private static ProjectModel MapProject(SqlDataReader reader)
        {
            return new ProjectModel
            {
                ProjectID = reader["ProjectID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectID"]) : 0,
                ProjectName = reader["ProjectName"]?.ToString() ?? string.Empty,
                ProjectDescription = reader["ProjectDescription"]?.ToString(),
                ProjectTypeID = reader["ProjectTypeID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectTypeID"]) : null,
                ParentProjectID = reader["ParentProjectID"] != DBNull.Value ? Convert.ToInt32(reader["ParentProjectID"]) : null,
                UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : null,
                DistrictID = reader["DistrictID"] != DBNull.Value ? Convert.ToInt32(reader["DistrictID"]) : null,
                ManagerID = reader["ManagerID"] != DBNull.Value ? Convert.ToInt32(reader["ManagerID"]) : null,
                StartDate = reader["StartDate"] != DBNull.Value ? Convert.ToDateTime(reader["StartDate"]) : null,
                Deadline = reader["Deadline"] != DBNull.Value ? Convert.ToDateTime(reader["Deadline"]) : null,
                CompletionDate = reader["CompletionDate"] != DBNull.Value ? Convert.ToDateTime(reader["CompletionDate"]) : null,
                ProjectBudget = reader["ProjectBudget"] != DBNull.Value ? Convert.ToDecimal(reader["ProjectBudget"]) : null,
                PriorityID = reader["PriorityID"] != DBNull.Value ? Convert.ToInt32(reader["PriorityID"]) : null,
                StatusID = reader["StatusID"] != DBNull.Value ? Convert.ToInt32(reader["StatusID"]) : null,
                LastSync = reader["LastSync"] != DBNull.Value ? Convert.ToDateTime(reader["LastSync"]) : null,
                Location = reader["Location"]?.ToString(),
                UniqueIdentifier = reader["UniqueIdentifier"]?.ToString(),
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }
    }
}