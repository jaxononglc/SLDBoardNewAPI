// =============================================
// MILESTONE BUDGET CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AnotherSLDBoard.Services;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MilestoneBudgetController(IConfiguration configuration, AuditService audit) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class MilestoneBudgetModel
        {
            public int MilestoneBudgetID { get; set; }
            public int? ProjectBudgetID { get; set; }
            public string MilestoneBudgetTitle { get; set; } = string.Empty;
            public DateTime? MilestoneBudgetDate { get; set; }
            public decimal MilestoneBudgetAmount { get; set; }
            public string? Description { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class MilestoneBudgetInsertModel
        {
            public int? ProjectBudgetID { get; set; }
            public string MilestoneBudgetTitle { get; set; } = string.Empty;
            public DateTime? MilestoneBudgetDate { get; set; }
            public decimal MilestoneBudgetAmount { get; set; }
            public string? Description { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class MilestoneBudgetUpdateModel : MilestoneBudgetInsertModel
        {
            public int MilestoneBudgetID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // ENDPOINTS
        // ─────────────────────────────────────

        // GET: api/MilestoneBudget
        [HttpGet]
        public IActionResult GetAll()
        {
            var milestones = new List<MilestoneBudgetModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_MilestoneBudget WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    milestones.Add(Map(reader));
                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/MilestoneBudget/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_MilestoneBudget WHERE MilestoneBudgetID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(Map(reader));
                return NotFound(new { message = "Milestone budget not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/MilestoneBudget/by-budget/{projectBudgetId}
        [HttpGet("by-budget/{projectBudgetId}")]
        public IActionResult GetByProjectBudget(int projectBudgetId)
        {
            var milestones = new List<MilestoneBudgetModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_MilestoneBudget WHERE ProjectBudgetID = @ProjectBudgetID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ProjectBudgetID", projectBudgetId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    milestones.Add(Map(reader));
                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/MilestoneBudget
        [HttpPost]
        public IActionResult Insert([FromBody] MilestoneBudgetInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_MilestoneBudget (ProjectBudgetID, MilestoneBudgetTitle, MilestoneBudgetDate, MilestoneBudgetAmount, Description, CreatedBy, CreatedDate, DelInd)
                    VALUES (@ProjectBudgetID, @Title, @Date, @Amount, @Description, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", model.MilestoneBudgetTitle);
                cmd.Parameters.AddWithValue("@Date", (object?)model.MilestoneBudgetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.MilestoneBudgetAmount);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                audit.Log(conn, "T_MilestoneBudget", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Milestone budget created successfully.", milestoneBudgetID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/MilestoneBudget/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] MilestoneBudgetUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                MilestoneBudgetModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_MilestoneBudget WHERE MilestoneBudgetID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = Map(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Milestone budget not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_MilestoneBudget 
                    SET ProjectBudgetID = @ProjectBudgetID, MilestoneBudgetTitle = @Title, MilestoneBudgetDate = @Date,
                        MilestoneBudgetAmount = @Amount, Description = @Description,
                        LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE MilestoneBudgetID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", model.MilestoneBudgetTitle);
                cmd.Parameters.AddWithValue("@Date", (object?)model.MilestoneBudgetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.MilestoneBudgetAmount);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("ProjectBudgetID",       old.ProjectBudgetID?.ToString(),         model.ProjectBudgetID?.ToString()),
                    ("MilestoneBudgetTitle",  old.MilestoneBudgetTitle,                model.MilestoneBudgetTitle),
                    ("MilestoneBudgetDate",   old.MilestoneBudgetDate?.ToString(),     model.MilestoneBudgetDate?.ToString()),
                    ("MilestoneBudgetAmount", old.MilestoneBudgetAmount.ToString(),    model.MilestoneBudgetAmount.ToString()),
                    ("Description",           old.Description,                         model.Description),
                };
                foreach (var (fieldName, oldVal, newVal) in fields)
                    if (oldVal != newVal)
                        audit.Log(conn, "T_MilestoneBudget", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);

                return Ok(new { message = "Milestone budget updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/MilestoneBudget/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_MilestoneBudget SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE MilestoneBudgetID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                audit.Log(conn, "T_MilestoneBudget", id, "DELETE", deletedBy);
                return Ok(new { message = "Milestone budget deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────

        private static MilestoneBudgetModel Map(SqlDataReader r) => new()
        {
            MilestoneBudgetID     = r["MilestoneBudgetID"] != DBNull.Value     ? Convert.ToInt32(r["MilestoneBudgetID"])       : 0,
            ProjectBudgetID       = r["ProjectBudgetID"] != DBNull.Value       ? Convert.ToInt32(r["ProjectBudgetID"])         : null,
            MilestoneBudgetTitle  = r["MilestoneBudgetTitle"]?.ToString() ?? string.Empty,
            MilestoneBudgetDate   = r["MilestoneBudgetDate"] != DBNull.Value   ? Convert.ToDateTime(r["MilestoneBudgetDate"])  : null,
            MilestoneBudgetAmount = r["MilestoneBudgetAmount"] != DBNull.Value ? Convert.ToDecimal(r["MilestoneBudgetAmount"]) : 0,
            Description           = r["Description"]?.ToString(),
            DelInd                = r["DelInd"] != DBNull.Value                && Convert.ToBoolean(r["DelInd"]),
            CreatedBy             = r["CreatedBy"] != DBNull.Value             ? Convert.ToInt32(r["CreatedBy"])               : null,
            CreatedDate           = r["CreatedDate"] != DBNull.Value           ? Convert.ToDateTime(r["CreatedDate"])          : null,
            LastModifiedBy        = r["LastModifiedBy"] != DBNull.Value        ? Convert.ToInt32(r["LastModifiedBy"])          : null,
            LastModifiedDate      = r["LastModifiedDate"] != DBNull.Value      ? Convert.ToDateTime(r["LastModifiedDate"])     : null,
        };
    }
}
