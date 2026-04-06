// =============================================
// PROJECT BUDGET CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AnotherSLDBoard.Services;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectBudgetController(IConfiguration configuration, AuditService audit) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class ProjectBudgetModel
        {
            public int ProjectBudgetID { get; set; }
            public int? ProjectID { get; set; }
            public string ProjectBudgetTitle { get; set; } = string.Empty;
            public DateTime? ProjectBudgetDate { get; set; }
            public string? Description { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class ProjectBudgetInsertModel
        {
            public int? ProjectID { get; set; }
            public string ProjectBudgetTitle { get; set; } = string.Empty;
            public DateTime? ProjectBudgetDate { get; set; }
            public string? Description { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class ProjectBudgetUpdateModel : ProjectBudgetInsertModel
        {
            public int ProjectBudgetID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // ENDPOINTS
        // ─────────────────────────────────────

        // GET: api/ProjectBudget
        [HttpGet]
        public IActionResult GetAll()
        {
            var budgets = new List<ProjectBudgetModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudget WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    budgets.Add(Map(reader));
                return Ok(budgets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/ProjectBudget/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudget WHERE ProjectBudgetID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(Map(reader));
                return NotFound(new { message = "Project budget not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/ProjectBudget/by-project/{projectId}
        [HttpGet("by-project/{projectId}")]
        public IActionResult GetByProject(int projectId)
        {
            var budgets = new List<ProjectBudgetModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudget WHERE ProjectID = @ProjectID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ProjectID", projectId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    budgets.Add(Map(reader));
                return Ok(budgets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/ProjectBudget
        [HttpPost]
        public IActionResult Insert([FromBody] ProjectBudgetInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_ProjectBudget (ProjectID, ProjectBudgetTitle, ProjectBudgetDate, Description, CreatedBy, CreatedDate, DelInd)
                    VALUES (@ProjectID, @Title, @Date, @Description, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", model.ProjectBudgetTitle);
                cmd.Parameters.AddWithValue("@Date", (object?)model.ProjectBudgetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                audit.Log(conn, "T_ProjectBudget", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Project budget created successfully.", projectBudgetID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/ProjectBudget/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ProjectBudgetUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                ProjectBudgetModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_ProjectBudget WHERE ProjectBudgetID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = Map(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Project budget not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_ProjectBudget 
                    SET ProjectID = @ProjectID, ProjectBudgetTitle = @Title, ProjectBudgetDate = @Date,
                        Description = @Description, LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE ProjectBudgetID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", model.ProjectBudgetTitle);
                cmd.Parameters.AddWithValue("@Date", (object?)model.ProjectBudgetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("ProjectID",          old.ProjectID?.ToString(),         model.ProjectID?.ToString()),
                    ("ProjectBudgetTitle", old.ProjectBudgetTitle,            model.ProjectBudgetTitle),
                    ("ProjectBudgetDate",  old.ProjectBudgetDate?.ToString(), model.ProjectBudgetDate?.ToString()),
                    ("Description",        old.Description,                   model.Description),
                };
                foreach (var (fieldName, oldVal, newVal) in fields)
                    if (oldVal != newVal)
                        audit.Log(conn, "T_ProjectBudget", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);

                return Ok(new { message = "Project budget updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/ProjectBudget/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_ProjectBudget SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE ProjectBudgetID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                audit.Log(conn, "T_ProjectBudget", id, "DELETE", deletedBy);
                return Ok(new { message = "Project budget deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────

        private static ProjectBudgetModel Map(SqlDataReader r) => new()
        {
            ProjectBudgetID   = r["ProjectBudgetID"] != DBNull.Value  ? Convert.ToInt32(r["ProjectBudgetID"])    : 0,
            ProjectID         = r["ProjectID"] != DBNull.Value        ? Convert.ToInt32(r["ProjectID"])          : null,
            ProjectBudgetTitle= r["ProjectBudgetTitle"]?.ToString() ?? string.Empty,
            ProjectBudgetDate = r["ProjectBudgetDate"] != DBNull.Value? Convert.ToDateTime(r["ProjectBudgetDate"]): null,
            Description       = r["Description"]?.ToString(),
            DelInd            = r["DelInd"] != DBNull.Value           && Convert.ToBoolean(r["DelInd"]),
            CreatedBy         = r["CreatedBy"] != DBNull.Value        ? Convert.ToInt32(r["CreatedBy"])          : null,
            CreatedDate       = r["CreatedDate"] != DBNull.Value      ? Convert.ToDateTime(r["CreatedDate"])     : null,
            LastModifiedBy    = r["LastModifiedBy"] != DBNull.Value   ? Convert.ToInt32(r["LastModifiedBy"])     : null,
            LastModifiedDate  = r["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(r["LastModifiedDate"]): null,
        };
    }
}
