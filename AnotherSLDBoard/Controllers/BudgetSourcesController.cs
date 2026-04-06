// =============================================
// BUDGET SOURCES CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AnotherSLDBoard.Services;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetSourcesController(IConfiguration configuration, AuditService audit) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class BudgetSourceModel
        {
            public int BudgetSourceID { get; set; }
            public int? ProjectBudgetID { get; set; }
            public string StakeholderName { get; set; } = string.Empty;
            public string? Organisation { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; } = string.Empty;
            public string? Remarks { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class BudgetSourceInsertModel
        {
            public int? ProjectBudgetID { get; set; }
            public string StakeholderName { get; set; } = string.Empty;
            public string? Organisation { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; } = string.Empty;
            public string? Remarks { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class BudgetSourceUpdateModel : BudgetSourceInsertModel
        {
            public int BudgetSourceID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // ENDPOINTS
        // ─────────────────────────────────────

        // GET: api/BudgetSources
        [HttpGet]
        public IActionResult GetAll()
        {
            var sources = new List<BudgetSourceModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudgetSources WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    sources.Add(Map(reader));
                return Ok(sources);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/BudgetSources/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudgetSources WHERE BudgetSourceID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(Map(reader));
                return NotFound(new { message = "Budget source not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/BudgetSources/by-budget/{projectBudgetId}
        [HttpGet("by-budget/{projectBudgetId}")]
        public IActionResult GetByProjectBudget(int projectBudgetId)
        {
            var sources = new List<BudgetSourceModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudgetSources WHERE ProjectBudgetID = @ProjectBudgetID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ProjectBudgetID", projectBudgetId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    sources.Add(Map(reader));
                return Ok(sources);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/BudgetSources/summary/by-budget/{projectBudgetId}
        [HttpGet("summary/by-budget/{projectBudgetId}")]
        public IActionResult GetSummary(int projectBudgetId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    SELECT 
                        ISNULL(SUM(CASE WHEN Status = 'Approved' THEN Amount ELSE 0 END), 0) AS ApprovedAmount,
                        ISNULL(SUM(CASE WHEN Status = 'Pending'  THEN Amount ELSE 0 END), 0) AS PendingAmount,
                        ISNULL(SUM(CASE WHEN Status = 'Draft'    THEN Amount ELSE 0 END), 0) AS DraftAmount,
                        COUNT(*) AS TotalSources
                    FROM T_ProjectBudgetSources 
                    WHERE ProjectBudgetID = @ProjectBudgetID AND DelInd = 0", conn);

                cmd.Parameters.AddWithValue("@ProjectBudgetID", projectBudgetId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Ok(new
                    {
                        approvedAmount = reader["ApprovedAmount"],
                        pendingAmount  = reader["PendingAmount"],
                        draftAmount    = reader["DraftAmount"],
                        totalSources   = reader["TotalSources"]
                    });
                }
                return Ok(new { approvedAmount = 0, pendingAmount = 0, draftAmount = 0, totalSources = 0 });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/BudgetSources
        [HttpPost]
        public IActionResult Insert([FromBody] BudgetSourceInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_ProjectBudgetSources (ProjectBudgetID, StakeholderName, Organisation, Amount, Status, Remarks, CreatedBy, CreatedDate, DelInd)
                    VALUES (@ProjectBudgetID, @StakeholderName, @Organisation, @Amount, @Status, @Remarks, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StakeholderName", model.StakeholderName);
                cmd.Parameters.AddWithValue("@Organisation", (object?)model.Organisation ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@Status", model.Status);
                cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                audit.Log(conn, "T_ProjectBudgetSources", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Budget source created successfully.", budgetSourceID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/BudgetSources/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BudgetSourceUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                BudgetSourceModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_ProjectBudgetSources WHERE BudgetSourceID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = Map(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Budget source not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_ProjectBudgetSources 
                    SET ProjectBudgetID = @ProjectBudgetID, StakeholderName = @StakeholderName, Organisation = @Organisation,
                        Amount = @Amount, Status = @Status, Remarks = @Remarks,
                        LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE BudgetSourceID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StakeholderName", model.StakeholderName);
                cmd.Parameters.AddWithValue("@Organisation", (object?)model.Organisation ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@Status", model.Status);
                cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("ProjectBudgetID", old.ProjectBudgetID?.ToString(), model.ProjectBudgetID?.ToString()),
                    ("StakeholderName", old.StakeholderName,             model.StakeholderName),
                    ("Organisation",    old.Organisation,                model.Organisation),
                    ("Amount",          old.Amount.ToString(),           model.Amount.ToString()),
                    ("Status",          old.Status,                      model.Status),
                    ("Remarks",         old.Remarks,                     model.Remarks),
                };
                foreach (var (fieldName, oldVal, newVal) in fields)
                    if (oldVal != newVal)
                        audit.Log(conn, "T_ProjectBudgetSources", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);

                return Ok(new { message = "Budget source updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/BudgetSources/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_ProjectBudgetSources SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE BudgetSourceID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                audit.Log(conn, "T_ProjectBudgetSources", id, "DELETE", deletedBy);
                return Ok(new { message = "Budget source deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────

        private static BudgetSourceModel Map(SqlDataReader r) => new()
        {
            BudgetSourceID   = r["BudgetSourceID"] != DBNull.Value   ? Convert.ToInt32(r["BudgetSourceID"])    : 0,
            ProjectBudgetID  = r["ProjectBudgetID"] != DBNull.Value  ? Convert.ToInt32(r["ProjectBudgetID"])   : null,
            StakeholderName  = r["StakeholderName"]?.ToString() ?? string.Empty,
            Organisation     = r["Organisation"]?.ToString(),
            Amount           = r["Amount"] != DBNull.Value           ? Convert.ToDecimal(r["Amount"])          : 0,
            Status           = r["Status"]?.ToString() ?? string.Empty,
            Remarks          = r["Remarks"]?.ToString(),
            DelInd           = r["DelInd"] != DBNull.Value           && Convert.ToBoolean(r["DelInd"]),
            CreatedBy        = r["CreatedBy"] != DBNull.Value        ? Convert.ToInt32(r["CreatedBy"])         : null,
            CreatedDate      = r["CreatedDate"] != DBNull.Value      ? Convert.ToDateTime(r["CreatedDate"])    : null,
            LastModifiedBy   = r["LastModifiedBy"] != DBNull.Value   ? Convert.ToInt32(r["LastModifiedBy"])    : null,
            LastModifiedDate = r["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(r["LastModifiedDate"]): null,
        };
    }
}
