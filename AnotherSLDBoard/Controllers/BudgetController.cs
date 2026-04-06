// =============================================
// BUDGET CONTROLLER
// SarawakLandSurveyNew API
// =============================================
/*
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetController(IConfiguration configuration, IHttpContextAccessor httpContextAccessor) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        // T_ProjectBudget Model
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

        // T_ProjectBudgetSources Model
        public class BudgetSourceModel
        {
            public int BudgetSourceID { get; set; }
            public int? ProjectID { get; set; }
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

        // T_BudgetDetails Model
        public class BudgetDetailModel
        {
            public int BudgetDetailID { get; set; }
            public int? ProjectBudgetID { get; set; }
            public int? UserID { get; set; }
            public string ItemName { get; set; } = string.Empty;
            public decimal? Quantity { get; set; }
            public decimal? UnitPrice { get; set; }
            public string? Category { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        // T_MilestoneBudget Model
        public class MilestoneBudgetModel
        {
            public int MilestoneBudgetID { get; set; }
            public int? ProjectBudgetID { get; set; }
            public string MilestoneBudgetTitle { get; set; } = string.Empty;
            public DateTime? MilestoneBudgetDate { get; set; }
            public string? Description { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        // T_Expenditures Model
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
            public DateTime? DateOfClaim { get; set; }
            public DateTime? PaymentDate { get; set; }
            public string? Purpose { get; set; }
            public string? ClaimStatus { get; set; }
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        // Insert/Update Models
        public class ProjectBudgetInsertModel
        {
            public int? ProjectID { get; set; }
            public string ProjectBudgetTitle { get; set; } = string.Empty;
            public DateTime? ProjectBudgetDate { get; set; }
            public string? Description { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class BudgetSourceInsertModel
        {
            public int? ProjectID { get; set; }
            public string StakeholderName { get; set; } = string.Empty;
            public string? Organisation { get; set; }
            public decimal Amount { get; set; }
            public string Status { get; set; } = string.Empty;
            public string? Remarks { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class BudgetDetailInsertModel
        {
            public int? ProjectBudgetID { get; set; }
            public int? UserID { get; set; }
            public string ItemName { get; set; } = string.Empty;
            public decimal? Quantity { get; set; }
            public decimal? UnitPrice { get; set; }
            public string? Category { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class MilestoneBudgetInsertModel
        {
            public int? ProjectBudgetID { get; set; }
            public string MilestoneBudgetTitle { get; set; } = string.Empty;
            public DateTime? MilestoneBudgetDate { get; set; }
            public string? Description { get; set; }
            public int? CreatedBy { get; set; }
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
            public DateTime? DateOfClaim { get; set; }
            public DateTime? PaymentDate { get; set; }
            public string? Purpose { get; set; }
            public string? ClaimStatus { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class ProjectBudgetUpdateModel : ProjectBudgetInsertModel
        {
            public int ProjectBudgetID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class BudgetSourceUpdateModel : BudgetSourceInsertModel
        {
            public int BudgetSourceID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class BudgetDetailUpdateModel : BudgetDetailInsertModel
        {
            public int BudgetDetailID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class MilestoneBudgetUpdateModel : MilestoneBudgetInsertModel
        {
            public int MilestoneBudgetID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class ExpenditureUpdateModel : ExpenditureInsertModel
        {
            public int ExpenditureID { get; set; }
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

        // =============================================
        // PROJECT BUDGET ENDPOINTS
        // =============================================

        // GET: api/Budget/project-budgets
        [HttpGet("project-budgets")]
        public IActionResult GetAllProjectBudgets()
        {
            var budgets = new List<ProjectBudgetModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudget WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    budgets.Add(MapProjectBudget(reader));
                return Ok(budgets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Budget/project-budgets/{id}
        [HttpGet("project-budgets/{id}")]
        public IActionResult GetProjectBudgetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudget WHERE ProjectBudgetID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(MapProjectBudget(reader));
                return NotFound(new { message = "Project budget not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/Budget/project-budgets
        [HttpPost("project-budgets")]
        public IActionResult InsertProjectBudget([FromBody] ProjectBudgetInsertModel model)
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

                WriteAuditLog(conn, "T_ProjectBudget", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Project budget created successfully.", projectBudgetID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Budget/project-budgets/{id}
        [HttpPut("project-budgets/{id}")]
        public IActionResult UpdateProjectBudget(int id, [FromBody] ProjectBudgetUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // Get old values
                ProjectBudgetModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_ProjectBudget WHERE ProjectBudgetID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read())
                        old = MapProjectBudget(reader);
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

                // Audit diff
                var fields = new[]
                {
                    ("ProjectID", old.ProjectID?.ToString(), model.ProjectID?.ToString()),
                    ("ProjectBudgetTitle", old.ProjectBudgetTitle, model.ProjectBudgetTitle),
                    ("ProjectBudgetDate", old.ProjectBudgetDate?.ToString(), model.ProjectBudgetDate?.ToString()),
                    ("Description", old.Description, model.Description),
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                {
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_ProjectBudget", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);
                }

                return Ok(new { message = "Project budget updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/Budget/project-budgets/{id}
        [HttpDelete("project-budgets/{id}")]
        public IActionResult DeleteProjectBudget(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_ProjectBudget SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE ProjectBudgetID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_ProjectBudget", id, "DELETE", deletedBy);

                return Ok(new { message = "Project budget deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // =============================================
        // BUDGET SOURCES ENDPOINTS
        // =============================================

        // GET: api/Budget/sources
        [HttpGet("sources")]
        public IActionResult GetAllBudgetSources()
        {
            var sources = new List<BudgetSourceModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudgetSources WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    sources.Add(MapBudgetSource(reader));
                return Ok(sources);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Budget/sources/by-project/{projectId}
        [HttpGet("sources/by-project/{projectId}")]
        public IActionResult GetBudgetSourcesByProject(int projectId)
        {
            var sources = new List<BudgetSourceModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_ProjectBudgetSources WHERE ProjectID = @ProjectID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ProjectID", projectId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    sources.Add(MapBudgetSource(reader));
                return Ok(sources);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/Budget/sources
        [HttpPost("sources")]
        public IActionResult InsertBudgetSource([FromBody] BudgetSourceInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_ProjectBudgetSources (ProjectID, StakeholderName, Organisation, Amount, Status, Remarks, CreatedBy, CreatedDate, DelInd)
                    VALUES (@ProjectID, @StakeholderName, @Organisation, @Amount, @Status, @Remarks, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StakeholderName", model.StakeholderName);
                cmd.Parameters.AddWithValue("@Organisation", (object?)model.Organisation ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@Status", model.Status);
                cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());

                WriteAuditLog(conn, "T_ProjectBudgetSources", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Budget source created successfully.", budgetSourceID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Budget/sources/{id}
        [HttpPut("sources/{id}")]
        public IActionResult UpdateBudgetSource(int id, [FromBody] BudgetSourceUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // Get old values
                BudgetSourceModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_ProjectBudgetSources WHERE BudgetSourceID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read())
                        old = MapBudgetSource(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Budget source not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_ProjectBudgetSources 
                    SET ProjectID = @ProjectID, StakeholderName = @StakeholderName, Organisation = @Organisation,
                        Amount = @Amount, Status = @Status, Remarks = @Remarks, LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE BudgetSourceID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StakeholderName", model.StakeholderName);
                cmd.Parameters.AddWithValue("@Organisation", (object?)model.Organisation ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@Status", model.Status);
                cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                // Audit diff
                var fields = new[]
                {
                    ("ProjectID", old.ProjectID?.ToString(), model.ProjectID?.ToString()),
                    ("StakeholderName", old.StakeholderName, model.StakeholderName),
                    ("Organisation", old.Organisation, model.Organisation),
                    ("Amount", old.Amount.ToString(), model.Amount.ToString()),
                    ("Status", old.Status, model.Status),
                    ("Remarks", old.Remarks, model.Remarks),
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                {
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_ProjectBudgetSources", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);
                }

                return Ok(new { message = "Budget source updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/Budget/sources/{id}
        [HttpDelete("sources/{id}")]
        public IActionResult DeleteBudgetSource(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_ProjectBudgetSources SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE BudgetSourceID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_ProjectBudgetSources", id, "DELETE", deletedBy);

                return Ok(new { message = "Budget source deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // =============================================
        // BUDGET DETAILS ENDPOINTS
        // =============================================

        // GET: api/Budget/details
        [HttpGet("details")]
        public IActionResult GetAllBudgetDetails()
        {
            var details = new List<BudgetDetailModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_BudgetDetails WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    details.Add(MapBudgetDetail(reader));
                return Ok(details);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Budget/details/by-budget/{projectBudgetId}
        [HttpGet("details/by-budget/{projectBudgetId}")]
        public IActionResult GetBudgetDetailsByBudget(int projectBudgetId)
        {
            var details = new List<BudgetDetailModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_BudgetDetails WHERE ProjectBudgetID = @ProjectBudgetID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ProjectBudgetID", projectBudgetId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    details.Add(MapBudgetDetail(reader));
                return Ok(details);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/Budget/details
        [HttpPost("details")]
        public IActionResult InsertBudgetDetail([FromBody] BudgetDetailInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_BudgetDetails (ProjectBudgetID, UserID, ItemName, Quantity, UnitPrice, Category, CreatedBy, CreatedDate, DelInd)
                    VALUES (@ProjectBudgetID, @UserID, @ItemName, @Quantity, @UnitPrice, @Category, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
                cmd.Parameters.AddWithValue("@Quantity", (object?)model.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitPrice", (object?)model.UnitPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", (object?)model.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());

                WriteAuditLog(conn, "T_BudgetDetails", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Budget detail created successfully.", budgetDetailID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Budget/details/{id}
        [HttpPut("details/{id}")]
        public IActionResult UpdateBudgetDetail(int id, [FromBody] BudgetDetailUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                BudgetDetailModel? old = null;
                using (var getCmd = new SqlCommand("SELECT * FROM T_BudgetDetails WHERE BudgetDetailID = @ID", conn))
                {
                    getCmd.Parameters.AddWithValue("@ID", id);
                    using var reader = getCmd.ExecuteReader();
                    if (reader.Read())
                        old = MapBudgetDetail(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Budget detail not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_BudgetDetails 
                    SET ProjectBudgetID = @ProjectBudgetID, UserID = @UserID, ItemName = @ItemName,
                        Quantity = @Quantity, UnitPrice = @UnitPrice, Category = @Category,
                        LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE BudgetDetailID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
                cmd.Parameters.AddWithValue("@Quantity", (object?)model.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitPrice", (object?)model.UnitPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", (object?)model.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("ProjectBudgetID", old.ProjectBudgetID?.ToString(), model.ProjectBudgetID?.ToString()),
                    ("UserID", old.UserID?.ToString(), model.UserID?.ToString()),
                    ("ItemName", old.ItemName, model.ItemName),
                    ("Quantity", old.Quantity?.ToString(), model.Quantity?.ToString()),
                    ("UnitPrice", old.UnitPrice?.ToString(), model.UnitPrice?.ToString()),
                    ("Category", old.Category, model.Category),
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                {
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_BudgetDetails", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);
                }

                return Ok(new { message = "Budget detail updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/Budget/details/{id}
        [HttpDelete("details/{id}")]
        public IActionResult DeleteBudgetDetail(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_BudgetDetails SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE BudgetDetailID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_BudgetDetails", id, "DELETE", deletedBy);

                return Ok(new { message = "Budget detail deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // =============================================
        // MILESTONE BUDGET ENDPOINTS
        // =============================================

        // GET: api/Budget/milestone-budgets
        [HttpGet("milestone-budgets")]
        public IActionResult GetAllMilestoneBudgets()
        {
            var milestones = new List<MilestoneBudgetModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_MilestoneBudget WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    milestones.Add(MapMilestoneBudget(reader));
                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Budget/milestone-budgets/by-budget/{projectBudgetId}
        [HttpGet("milestone-budgets/by-budget/{projectBudgetId}")]
        public IActionResult GetMilestoneBudgetsByBudget(int projectBudgetId)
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
                    milestones.Add(MapMilestoneBudget(reader));
                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/Budget/milestone-budgets
        [HttpPost("milestone-budgets")]
        public IActionResult InsertMilestoneBudget([FromBody] MilestoneBudgetInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_MilestoneBudget (ProjectBudgetID, MilestoneBudgetTitle, MilestoneBudgetDate, Description, CreatedBy, CreatedDate, DelInd)
                    VALUES (@ProjectBudgetID, @Title, @Date, @Description, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", model.MilestoneBudgetTitle);
                cmd.Parameters.AddWithValue("@Date", (object?)model.MilestoneBudgetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());

                WriteAuditLog(conn, "T_MilestoneBudget", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Milestone budget created successfully.", milestoneBudgetID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Budget/milestone-budgets/{id}
        [HttpPut("milestone-budgets/{id}")]
        public IActionResult UpdateMilestoneBudget(int id, [FromBody] MilestoneBudgetUpdateModel model)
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
                    if (reader.Read())
                        old = MapMilestoneBudget(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Milestone budget not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_MilestoneBudget 
                    SET ProjectBudgetID = @ProjectBudgetID, MilestoneBudgetTitle = @Title, MilestoneBudgetDate = @Date,
                        Description = @Description, LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE MilestoneBudgetID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectBudgetID", (object?)model.ProjectBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Title", model.MilestoneBudgetTitle);
                cmd.Parameters.AddWithValue("@Date", (object?)model.MilestoneBudgetDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("ProjectBudgetID", old.ProjectBudgetID?.ToString(), model.ProjectBudgetID?.ToString()),
                    ("MilestoneBudgetTitle", old.MilestoneBudgetTitle, model.MilestoneBudgetTitle),
                    ("MilestoneBudgetDate", old.MilestoneBudgetDate?.ToString(), model.MilestoneBudgetDate?.ToString()),
                    ("Description", old.Description, model.Description),
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                {
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_MilestoneBudget", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);
                }

                return Ok(new { message = "Milestone budget updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/Budget/milestone-budgets/{id}
        [HttpDelete("milestone-budgets/{id}")]
        public IActionResult DeleteMilestoneBudget(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_MilestoneBudget SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE MilestoneBudgetID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_MilestoneBudget", id, "DELETE", deletedBy);

                return Ok(new { message = "Milestone budget deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // =============================================
        // EXPENDITURES ENDPOINTS
        // =============================================

        // GET: api/Budget/expenditures
        [HttpGet("expenditures")]
        public IActionResult GetAllExpenditures()
        {
            var expenditures = new List<ExpenditureModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_Expenditures WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    expenditures.Add(MapExpenditure(reader));
                return Ok(expenditures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Budget/expenditures/by-project/{projectId}
        [HttpGet("expenditures/by-project/{projectId}")]
        public IActionResult GetExpendituresByProject(int projectId)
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
                    expenditures.Add(MapExpenditure(reader));
                return Ok(expenditures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/Budget/expenditures/by-detail/{budgetDetailId}
        [HttpGet("expenditures/by-detail/{budgetDetailId}")]
        public IActionResult GetExpendituresByBudgetDetail(int budgetDetailId)
        {
            var expenditures = new List<ExpenditureModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_Expenditures WHERE BudgetDetailID = @BudgetDetailID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@BudgetDetailID", budgetDetailId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    expenditures.Add(MapExpenditure(reader));
                return Ok(expenditures);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/Budget/expenditures
        [HttpPost("expenditures")]
        public IActionResult InsertExpenditure([FromBody] ExpenditureInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_Expenditures (ProjectID, MilestoneID, BudgetDetailID, InvoiceNumber, ClaimTitle, Description, 
                        Amount, DateOfClaim, PaymentDate, Purpose, ClaimStatus, CreatedBy, CreatedDate, DelInd)
                    VALUES (@ProjectID, @MilestoneID, @BudgetDetailID, @InvoiceNumber, @ClaimTitle, @Description, 
                        @Amount, @DateOfClaim, @PaymentDate, @Purpose, @ClaimStatus, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneID", (object?)model.MilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BudgetDetailID", (object?)model.BudgetDetailID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InvoiceNumber", (object?)model.InvoiceNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimTitle", (object?)model.ClaimTitle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@DateOfClaim", (object?)model.DateOfClaim ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentDate", (object?)model.PaymentDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Purpose", (object?)model.Purpose ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimStatus", (object?)model.ClaimStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());

                WriteAuditLog(conn, "T_Expenditures", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Expenditure created successfully.", expenditureID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/Budget/expenditures/{id}
        [HttpPut("expenditures/{id}")]
        public IActionResult UpdateExpenditure(int id, [FromBody] ExpenditureUpdateModel model)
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
                    if (reader.Read())
                        old = MapExpenditure(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Expenditure not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_Expenditures 
                    SET ProjectID = @ProjectID, MilestoneID = @MilestoneID, BudgetDetailID = @BudgetDetailID,
                        InvoiceNumber = @InvoiceNumber, ClaimTitle = @ClaimTitle, Description = @Description,
                        Amount = @Amount, DateOfClaim = @DateOfClaim, PaymentDate = @PaymentDate,
                        Purpose = @Purpose, ClaimStatus = @ClaimStatus, LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE ExpenditureID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneID", (object?)model.MilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BudgetDetailID", (object?)model.BudgetDetailID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@InvoiceNumber", (object?)model.InvoiceNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimTitle", (object?)model.ClaimTitle ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Amount", model.Amount);
                cmd.Parameters.AddWithValue("@DateOfClaim", (object?)model.DateOfClaim ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PaymentDate", (object?)model.PaymentDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Purpose", (object?)model.Purpose ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ClaimStatus", (object?)model.ClaimStatus ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("ProjectID", old.ProjectID?.ToString(), model.ProjectID?.ToString()),
                    ("MilestoneID", old.MilestoneID?.ToString(), model.MilestoneID?.ToString()),
                    ("BudgetDetailID", old.BudgetDetailID?.ToString(), model.BudgetDetailID?.ToString()),
                    ("InvoiceNumber", old.InvoiceNumber, model.InvoiceNumber),
                    ("ClaimTitle", old.ClaimTitle, model.ClaimTitle),
                    ("Amount", old.Amount.ToString(), model.Amount.ToString()),
                    ("ClaimStatus", old.ClaimStatus, model.ClaimStatus),
                };

                foreach (var (fieldName, oldVal, newVal) in fields)
                {
                    if (oldVal != newVal)
                        WriteAuditLog(conn, "T_Expenditures", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);
                }

                return Ok(new { message = "Expenditure updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/Budget/expenditures/{id}
        [HttpDelete("expenditures/{id}")]
        public IActionResult DeleteExpenditure(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_Expenditures SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE ExpenditureID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                WriteAuditLog(conn, "T_Expenditures", id, "DELETE", deletedBy);

                return Ok(new { message = "Expenditure deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // =============================================
        // DASHBOARD / REPORTING ENDPOINTS
        // =============================================

        // GET: api/Budget/summary/by-project/{projectId}
        [HttpGet("summary/by-project/{projectId}")]
        public IActionResult GetBudgetSummaryByProject(int projectId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                // Total budget from sources
                var totalBudgetCmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM T_ProjectBudgetSources WHERE ProjectID = @ProjectID AND DelInd = 0 AND Status = 'Approved'", conn);
                totalBudgetCmd.Parameters.AddWithValue("@ProjectID", projectId);
                decimal totalBudget = Convert.ToDecimal(totalBudgetCmd.ExecuteScalar());

                // Total expenditures
                var totalExpenditureCmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM T_Expenditures WHERE ProjectID = @ProjectID AND DelInd = 0 AND ClaimStatus = 'Paid'", conn);
                totalExpenditureCmd.Parameters.AddWithValue("@ProjectID", projectId);
                decimal totalExpenditure = Convert.ToDecimal(totalExpenditureCmd.ExecuteScalar());

                // Pending claims
                var pendingClaimsCmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM T_Expenditures WHERE ProjectID = @ProjectID AND DelInd = 0 AND ClaimStatus IN ('Pending', 'Submitted')", conn);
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

        // GET: api/Budget/sources/summary/by-project/{projectId}
        [HttpGet("sources/summary/by-project/{projectId}")]
        public IActionResult GetBudgetSourcesSummary(int projectId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                var cmd = new SqlCommand(@"
                    SELECT 
                        ISNULL(SUM(CASE WHEN Status = 'Approved' THEN Amount ELSE 0 END), 0) AS ApprovedAmount,
                        ISNULL(SUM(CASE WHEN Status = 'Pending' THEN Amount ELSE 0 END), 0) AS PendingAmount,
                        ISNULL(SUM(CASE WHEN Status = 'Draft' THEN Amount ELSE 0 END), 0) AS DraftAmount,
                        COUNT(*) AS TotalSources
                    FROM T_ProjectBudgetSources 
                    WHERE ProjectID = @ProjectID AND DelInd = 0", conn);

                cmd.Parameters.AddWithValue("@ProjectID", projectId);
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Ok(new
                    {
                        approvedAmount = reader["ApprovedAmount"],
                        pendingAmount = reader["PendingAmount"],
                        draftAmount = reader["DraftAmount"],
                        totalSources = reader["TotalSources"]
                    });
                }
                return Ok(new { approvedAmount = 0, pendingAmount = 0, draftAmount = 0, totalSources = 0 });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // =============================================
        // PRIVATE HELPERS - MAP READER TO MODELS
        // =============================================

        private static ProjectBudgetModel MapProjectBudget(SqlDataReader reader)
        {
            return new ProjectBudgetModel
            {
                ProjectBudgetID = reader["ProjectBudgetID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectBudgetID"]) : 0,
                ProjectID = reader["ProjectID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectID"]) : null,
                ProjectBudgetTitle = reader["ProjectBudgetTitle"]?.ToString() ?? string.Empty,
                ProjectBudgetDate = reader["ProjectBudgetDate"] != DBNull.Value ? Convert.ToDateTime(reader["ProjectBudgetDate"]) : null,
                Description = reader["Description"]?.ToString(),
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }

        private static BudgetSourceModel MapBudgetSource(SqlDataReader reader)
        {
            return new BudgetSourceModel
            {
                BudgetSourceID = reader["BudgetSourceID"] != DBNull.Value ? Convert.ToInt32(reader["BudgetSourceID"]) : 0,
                ProjectID = reader["ProjectID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectID"]) : null,
                StakeholderName = reader["StakeholderName"]?.ToString() ?? string.Empty,
                Organisation = reader["Organisation"]?.ToString(),
                Amount = reader["Amount"] != DBNull.Value ? Convert.ToDecimal(reader["Amount"]) : 0,
                Status = reader["Status"]?.ToString() ?? string.Empty,
                Remarks = reader["Remarks"]?.ToString(),
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }

        private static BudgetDetailModel MapBudgetDetail(SqlDataReader reader)
        {
            return new BudgetDetailModel
            {
                BudgetDetailID = reader["BudgetDetailID"] != DBNull.Value ? Convert.ToInt32(reader["BudgetDetailID"]) : 0,
                ProjectBudgetID = reader["ProjectBudgetID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectBudgetID"]) : null,
                UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : null,
                ItemName = reader["ItemName"]?.ToString() ?? string.Empty,
                Quantity = reader["Quantity"] != DBNull.Value ? Convert.ToDecimal(reader["Quantity"]) : null,
                UnitPrice = reader["UnitPrice"] != DBNull.Value ? Convert.ToDecimal(reader["UnitPrice"]) : null,
                Category = reader["Category"]?.ToString(),
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }

        private static MilestoneBudgetModel MapMilestoneBudget(SqlDataReader reader)
        {
            return new MilestoneBudgetModel
            {
                MilestoneBudgetID = reader["MilestoneBudgetID"] != DBNull.Value ? Convert.ToInt32(reader["MilestoneBudgetID"]) : 0,
                ProjectBudgetID = reader["ProjectBudgetID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectBudgetID"]) : null,
                MilestoneBudgetTitle = reader["MilestoneBudgetTitle"]?.ToString() ?? string.Empty,
                MilestoneBudgetDate = reader["MilestoneBudgetDate"] != DBNull.Value ? Convert.ToDateTime(reader["MilestoneBudgetDate"]) : null,
                Description = reader["Description"]?.ToString(),
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }

        private static ExpenditureModel MapExpenditure(SqlDataReader reader)
        {
            return new ExpenditureModel
            {
                ExpenditureID = reader["ExpenditureID"] != DBNull.Value ? Convert.ToInt32(reader["ExpenditureID"]) : 0,
                ProjectID = reader["ProjectID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectID"]) : null,
                MilestoneID = reader["MilestoneID"] != DBNull.Value ? Convert.ToInt32(reader["MilestoneID"]) : null,
                BudgetDetailID = reader["BudgetDetailID"] != DBNull.Value ? Convert.ToInt32(reader["BudgetDetailID"]) : null,
                InvoiceNumber = reader["InvoiceNumber"]?.ToString(),
                ClaimTitle = reader["ClaimTitle"]?.ToString(),
                Description = reader["Description"]?.ToString(),
                Amount = reader["Amount"] != DBNull.Value ? Convert.ToDecimal(reader["Amount"]) : 0,
                DateOfClaim = reader["DateOfClaim"] != DBNull.Value ? Convert.ToDateTime(reader["DateOfClaim"]) : null,
                PaymentDate = reader["PaymentDate"] != DBNull.Value ? Convert.ToDateTime(reader["PaymentDate"]) : null,
                Purpose = reader["Purpose"]?.ToString(),
                ClaimStatus = reader["ClaimStatus"]?.ToString(),
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }
    }
}
*/