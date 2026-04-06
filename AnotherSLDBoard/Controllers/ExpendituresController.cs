// =============================================
// EXPENDITURES CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AnotherSLDBoard.Services;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpendituresController(IConfiguration configuration, AuditService audit) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class ExpenditureModel
        {
            public int ExpenditureID { get; set; }
            public int? ProjectID { get; set; }
            public int? MilestoneID { get; set; }
            public int? BudgetDetailID { get; set; }
            public string? InvoiceNumber { get; set; }
            public string? ClaimTitle { get; set; }
            public string? Description { get; set; }
            public decimal Amount { get; set; }
            public DateTime? ClaimDate { get; set; }
            public DateTime? PaymentDate { get; set; }
            public string? Purpose { get; set; }
            public string? ClaimStatus { get; set; }
            public int? ApprovedBy { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class ExpenditureInsertModel
        {
            public int? ProjectID { get; set; }
            public int? MilestoneID { get; set; }
            public int? BudgetDetailID { get; set; }
            public string? InvoiceNumber { get; set; }
            public string? ClaimTitle { get; set; }
            public string? Description { get; set; }
            public decimal Amount { get; set; }
            public DateTime? ClaimDate { get; set; }
            public DateTime? PaymentDate { get; set; }
            public string? Purpose { get; set; }
            public string? ClaimStatus { get; set; }
            public int? ApprovedBy { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class ExpenditureUpdateModel : ExpenditureInsertModel
        {
            public int ExpenditureID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // ENDPOINTS
        // ─────────────────────────────────────

        // GET: api/Expenditures
        [HttpGet]
        public IActionResult GetAll()
        {
            var expenditures = new List<ExpenditureModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_Expenditures WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    expenditures.Add(Map(reader));
                return Ok(expenditures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Expenditures/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_Expenditures WHERE ExpenditureID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(Map(reader));
                return NotFound(new { message = "Expenditure not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Expenditures/by-project/{projectId}
        [HttpGet("by-project/{projectId}")]
        public IActionResult GetByProject(int projectId)
        {
            var expenditures = new List<ExpenditureModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_Expenditures WHERE ProjectID = @ProjectID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ProjectID", projectId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    expenditures.Add(Map(reader));
                return Ok(expenditures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Expenditures/by-milestone/{milestoneId}
        [HttpGet("by-milestone/{milestoneId}")]
        public IActionResult GetByMilestone(int milestoneId)
        {
            var expenditures = new List<ExpenditureModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_Expenditures WHERE MilestoneID = @MilestoneID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@MilestoneID", milestoneId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    expenditures.Add(Map(reader));
                return Ok(expenditures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Expenditures/summary/by-project/{projectId}
        [HttpGet("summary/by-project/{projectId}")]
        public IActionResult GetSummaryByProject(int projectId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var totalBudgetCmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Amount), 0) FROM T_ProjectBudgetSources WHERE ProjectID = @ProjectID AND DelInd = 0 AND Status = 'Approved'", conn);
                totalBudgetCmd.Parameters.AddWithValue("@ProjectID", projectId);
                decimal totalBudget = Convert.ToDecimal(totalBudgetCmd.ExecuteScalar());

                var totalExpenditureCmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Amount), 0) FROM T_Expenditures WHERE ProjectID = @ProjectID AND DelInd = 0 AND ClaimStatus = 'Paid'", conn);
                totalExpenditureCmd.Parameters.AddWithValue("@ProjectID", projectId);
                decimal totalExpenditure = Convert.ToDecimal(totalExpenditureCmd.ExecuteScalar());

                var pendingClaimsCmd = new SqlCommand(
                    "SELECT ISNULL(SUM(Amount), 0) FROM T_Expenditures WHERE ProjectID = @ProjectID AND DelInd = 0 AND ClaimStatus IN ('Pending', 'Submitted')", conn);
                pendingClaimsCmd.Parameters.AddWithValue("@ProjectID", projectId);
                decimal pendingClaims = Convert.ToDecimal(pendingClaimsCmd.ExecuteScalar());

                return Ok(new
                {
                    projectId,
                    totalBudget,
                    totalExpenditure,
                    pendingClaims,
                    remainingBudget = totalBudget - totalExpenditure
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/Expenditures
        [HttpPost]
        public IActionResult Insert([FromBody] ExpenditureInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_Expenditures 
                        (ProjectID, MilestoneID, BudgetDetailID, InvoiceNumber, ClaimTitle, Description,
                         Amount, ClaimDate, PaymentDate, Purpose, ClaimStatus, ApprovedBy, CreatedBy, CreatedDate, DelInd)
                    VALUES 
                        (@ProjectID, @MilestoneID, @BudgetDetailID, @InvoiceNumber, @ClaimTitle, @Description,
                         @Amount, @ClaimDate, @PaymentDate, @Purpose, @ClaimStatus, @ApprovedBy, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneID", (object?)model.MilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BudgetDetailID", (object?)model.BudgetDetailID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InvoiceNumber", (object?)model.InvoiceNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimTitle", (object?)model.ClaimTitle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@ClaimDate", (object?)model.ClaimDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentDate", (object?)model.PaymentDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Purpose", (object?)model.Purpose ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimStatus", (object?)model.ClaimStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ApprovedBy", (object?)model.ApprovedBy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                audit.Log(conn, "T_Expenditures", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Expenditure created successfully.", expenditureID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Expenditures/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ExpenditureUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                ExpenditureModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_Expenditures WHERE ExpenditureID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read()) old = Map(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Expenditure not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_Expenditures 
                    SET ProjectID = @ProjectID, MilestoneID = @MilestoneID, BudgetDetailID = @BudgetDetailID,
                        InvoiceNumber = @InvoiceNumber, ClaimTitle = @ClaimTitle, Description = @Description,
                        Amount = @Amount, ClaimDate = @ClaimDate, PaymentDate = @PaymentDate,
                        Purpose = @Purpose, ClaimStatus = @ClaimStatus, ApprovedBy = @ApprovedBy,
                        LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE ExpenditureID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneID", (object?)model.MilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BudgetDetailID", (object?)model.BudgetDetailID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InvoiceNumber", (object?)model.InvoiceNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimTitle", (object?)model.ClaimTitle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@ClaimDate", (object?)model.ClaimDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentDate", (object?)model.PaymentDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Purpose", (object?)model.Purpose ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimStatus", (object?)model.ClaimStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ApprovedBy", (object?)model.ApprovedBy ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("ProjectID",      old.ProjectID?.ToString(),      model.ProjectID?.ToString()),
                    ("MilestoneID",    old.MilestoneID?.ToString(),    model.MilestoneID?.ToString()),
                    ("BudgetDetailID", old.BudgetDetailID?.ToString(), model.BudgetDetailID?.ToString()),
                    ("InvoiceNumber",  old.InvoiceNumber,              model.InvoiceNumber),
                    ("ClaimTitle",     old.ClaimTitle,                 model.ClaimTitle),
                    ("Amount",         old.Amount.ToString(),          model.Amount.ToString()),
                    ("ClaimStatus",    old.ClaimStatus,                model.ClaimStatus),
                    ("ApprovedBy",     old.ApprovedBy?.ToString(),     model.ApprovedBy?.ToString()),
                };
                foreach (var (fieldName, oldVal, newVal) in fields)
                    if (oldVal != newVal)
                        audit.Log(conn, "T_Expenditures", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);

                return Ok(new { message = "Expenditure updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/Expenditures/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_Expenditures SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE ExpenditureID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                audit.Log(conn, "T_Expenditures", id, "DELETE", deletedBy);
                return Ok(new { message = "Expenditure deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────

        private static ExpenditureModel Map(SqlDataReader r) => new()
        {
            ExpenditureID    = r["ExpenditureID"] != DBNull.Value    ? Convert.ToInt32(r["ExpenditureID"])     : 0,
            ProjectID        = r["ProjectID"] != DBNull.Value        ? Convert.ToInt32(r["ProjectID"])         : null,
            MilestoneID      = r["MilestoneID"] != DBNull.Value      ? Convert.ToInt32(r["MilestoneID"])       : null,
            BudgetDetailID   = r["BudgetDetailID"] != DBNull.Value   ? Convert.ToInt32(r["BudgetDetailID"])    : null,
            InvoiceNumber    = r["InvoiceNumber"]?.ToString(),
            ClaimTitle       = r["ClaimTitle"]?.ToString(),
            Description      = r["Description"]?.ToString(),
            Amount           = r["Amount"] != DBNull.Value           ? Convert.ToDecimal(r["Amount"])          : 0,
            ClaimDate        = r["ClaimDate"] != DBNull.Value        ? Convert.ToDateTime(r["ClaimDate"])      : null,
            PaymentDate      = r["PaymentDate"] != DBNull.Value      ? Convert.ToDateTime(r["PaymentDate"])    : null,
            Purpose          = r["Purpose"]?.ToString(),
            ClaimStatus      = r["ClaimStatus"]?.ToString(),
            ApprovedBy       = r["ApprovedBy"] != DBNull.Value       ? Convert.ToInt32(r["ApprovedBy"])        : null,
            DelInd           = r["DelInd"] != DBNull.Value           && Convert.ToBoolean(r["DelInd"]),
            CreatedBy        = r["CreatedBy"] != DBNull.Value        ? Convert.ToInt32(r["CreatedBy"])         : null,
            CreatedDate      = r["CreatedDate"] != DBNull.Value      ? Convert.ToDateTime(r["CreatedDate"])    : null,
            LastModifiedBy   = r["LastModifiedBy"] != DBNull.Value   ? Convert.ToInt32(r["LastModifiedBy"])    : null,
            LastModifiedDate = r["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(r["LastModifiedDate"]): null,
        };
    }
}
