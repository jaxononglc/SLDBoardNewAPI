// =============================================
// BUDGET DETAILS CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using AnotherSLDBoard.Services;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetDetailsController(IConfiguration configuration, AuditService audit) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class BudgetDetailModel
        {
            public int BudgetDetailID { get; set; }
            public int? MilestoneBudgetID { get; set; }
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

        public class BudgetDetailInsertModel
        {
            public int? MilestoneBudgetID { get; set; }
            public int? UserID { get; set; }
            public string ItemName { get; set; } = string.Empty;
            public decimal? Quantity { get; set; }
            public decimal? UnitPrice { get; set; }
            public string? Category { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class BudgetDetailUpdateModel : BudgetDetailInsertModel
        {
            public int BudgetDetailID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // ENDPOINTS
        // ─────────────────────────────────────

        // GET: api/BudgetDetails
        [HttpGet]
        public IActionResult GetAll()
        {
            var details = new List<BudgetDetailModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_BudgetDetails WHERE DelInd = 0", conn);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    details.Add(Map(reader));
                return Ok(details);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/BudgetDetails/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_BudgetDetails WHERE BudgetDetailID = @ID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(Map(reader));
                return NotFound(new { message = "Budget detail not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // GET: api/BudgetDetails/by-milestone-budget/{milestoneBudgetId}
        [HttpGet("by-milestone-budget/{milestoneBudgetId}")]
        public IActionResult GetByMilestoneBudget(int milestoneBudgetId)
        {
            var details = new List<BudgetDetailModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("SELECT * FROM T_BudgetDetails WHERE MilestoneBudgetID = @MilestoneBudgetID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@MilestoneBudgetID", milestoneBudgetId);
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    details.Add(Map(reader));
                return Ok(details);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // POST: api/BudgetDetails
        [HttpPost]
        public IActionResult Insert([FromBody] BudgetDetailInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    INSERT INTO T_BudgetDetails (MilestoneBudgetID, UserID, ItemName, Quantity, UnitPrice, Category, CreatedBy, CreatedDate, DelInd)
                    VALUES (@MilestoneBudgetID, @UserID, @ItemName, @Quantity, @UnitPrice, @Category, @CreatedBy, GETDATE(), 0);
                    SELECT SCOPE_IDENTITY();", conn);

                cmd.Parameters.AddWithValue("@MilestoneBudgetID", (object?)model.MilestoneBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
                cmd.Parameters.AddWithValue("@Quantity", (object?)model.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitPrice", (object?)model.UnitPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", (object?)model.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                int newID = Convert.ToInt32(cmd.ExecuteScalar());
                audit.Log(conn, "T_BudgetDetails", newID, "INSERT", model.CreatedBy);

                return Ok(new { message = "Budget detail created successfully.", budgetDetailID = newID });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // PUT: api/BudgetDetails/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BudgetDetailUpdateModel model)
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
                    if (reader.Read()) old = Map(reader);
                }

                if (old == null)
                    return NotFound(new { message = "Budget detail not found." });

                using var cmd = new SqlCommand(@"
                    UPDATE T_BudgetDetails 
                    SET MilestoneBudgetID = @MilestoneBudgetID, UserID = @UserID, ItemName = @ItemName,
                        Quantity = @Quantity, UnitPrice = @UnitPrice, Category = @Category,
                        LastModifiedBy = @LastModifiedBy, LastModifiedDate = GETDATE()
                    WHERE BudgetDetailID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@MilestoneBudgetID", (object?)model.MilestoneBudgetID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserID", (object?)model.UserID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
                cmd.Parameters.AddWithValue("@Quantity", (object?)model.Quantity ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UnitPrice", (object?)model.UnitPrice ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Category", (object?)model.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                var fields = new[]
                {
                    ("MilestoneBudgetID", old.MilestoneBudgetID?.ToString(), model.MilestoneBudgetID?.ToString()),
                    ("UserID",            old.UserID?.ToString(),            model.UserID?.ToString()),
                    ("ItemName",          old.ItemName,                      model.ItemName),
                    ("Quantity",          old.Quantity?.ToString(),          model.Quantity?.ToString()),
                    ("UnitPrice",         old.UnitPrice?.ToString(),         model.UnitPrice?.ToString()),
                    ("Category",          old.Category,                      model.Category),
                };
                foreach (var (fieldName, oldVal, newVal) in fields)
                    if (oldVal != newVal)
                        audit.Log(conn, "T_BudgetDetails", id, "UPDATE", model.LastModifiedBy, fieldName, oldVal, newVal);

                return Ok(new { message = "Budget detail updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // DELETE: api/BudgetDetails/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var cmd = new SqlCommand("UPDATE T_BudgetDetails SET DelInd = 1, LastModifiedBy = @DeletedBy, LastModifiedDate = GETDATE() WHERE BudgetDetailID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);
                cmd.ExecuteNonQuery();

                audit.Log(conn, "T_BudgetDetails", id, "DELETE", deletedBy);
                return Ok(new { message = "Budget detail deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // MAPPER
        // ─────────────────────────────────────

        private static BudgetDetailModel Map(SqlDataReader r) => new()
        {
            BudgetDetailID    = r["BudgetDetailID"] != DBNull.Value    ? Convert.ToInt32(r["BudgetDetailID"])    : 0,
            MilestoneBudgetID = r["MilestoneBudgetID"] != DBNull.Value ? Convert.ToInt32(r["MilestoneBudgetID"]) : null,
            UserID            = r["UserID"] != DBNull.Value            ? Convert.ToInt32(r["UserID"])            : null,
            ItemName          = r["ItemName"]?.ToString() ?? string.Empty,
            Quantity          = r["Quantity"] != DBNull.Value          ? Convert.ToDecimal(r["Quantity"])        : null,
            UnitPrice         = r["UnitPrice"] != DBNull.Value         ? Convert.ToDecimal(r["UnitPrice"])       : null,
            Category          = r["Category"]?.ToString(),
            DelInd            = r["DelInd"] != DBNull.Value            && Convert.ToBoolean(r["DelInd"]),
            CreatedBy         = r["CreatedBy"] != DBNull.Value         ? Convert.ToInt32(r["CreatedBy"])         : null,
            CreatedDate       = r["CreatedDate"] != DBNull.Value       ? Convert.ToDateTime(r["CreatedDate"])    : null,
            LastModifiedBy    = r["LastModifiedBy"] != DBNull.Value    ? Convert.ToInt32(r["LastModifiedBy"])    : null,
            LastModifiedDate  = r["LastModifiedDate"] != DBNull.Value  ? Convert.ToDateTime(r["LastModifiedDate"]): null,
        };
    }
}
