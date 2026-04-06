// =============================================
// ATTACHMENT TYPE CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SarawakLandSurveyNew.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentTypeController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODEL
        // ─────────────────────────────────────

        public class AttachmentTypeModel
        {
            public int TypeID { get; set; }
            public string TypeName { get; set; } = string.Empty;
            public bool? DelInd { get; set; }
            public DateTime? CreatedDate { get; set; }
        }

        // ─────────────────────────────────────
        // GET: api/AttachmentType
        // List all active attachment types for dropdowns
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllTypes()
        {
            var types = new List<AttachmentTypeModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                // Standard SQL query since this is a simple reference table
                string sql = "SELECT * FROM T_AttachmentsTypes WHERE DelInd = 0 OR DelInd IS NULL";
                using var cmd = new SqlCommand(sql, conn);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    types.Add(new AttachmentTypeModel
                    {
                        TypeID = (int)reader["TypeID"],
                        TypeName = reader["TypeName"].ToString()!,
                        CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime)reader["CreatedDate"] : null
                    });
                }
                return Ok(types);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching types.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/AttachmentType
        // Add a new type (e.g., "Site Photo", "Survey Map")
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult CreateType([FromBody] string typeName)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                string sql = "INSERT INTO T_AttachmentsTypes (TypeName, DelInd, CreatedDate) VALUES (@TypeName, 0, GETDATE())";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TypeName", typeName);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Attachment type created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating type.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/AttachmentType/{id}
        // Soft delete a type
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteType(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                string sql = "UPDATE T_AttachmentsTypes SET DelInd = 1 WHERE TypeID = @TypeID";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TypeID", id);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Type deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting type.", error = ex.Message });
            }
        }
    }
}