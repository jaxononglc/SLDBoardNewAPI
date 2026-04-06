// =============================================
// DEPARTMENT CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class DepartmentModel
        {
            public int DepartmentID { get; set; }
            public string DepartmentName { get; set; } = string.Empty;
            public bool DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class DepartmentInsertModel
        {
            public string DepartmentName { get; set; } = string.Empty;
            public int? CreatedBy { get; set; }
        }

        public class DepartmentUpdateModel
        {
            public string DepartmentName { get; set; } = string.Empty;
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // GET: api/Department
        // Get all departments
        // ─────────────────────────────────────
        [HttpGet]
        public IActionResult GetAllDepartments()
        {
            var departments = new List<DepartmentModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllDepartments", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    departments.Add(MapDepartment(reader));

                return Ok(departments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Department/{id}
        // Get department by ID
        // ─────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetDepartmentByID(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetDepartmentByID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DepartmentID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(MapDepartment(reader));

                return NotFound(new { message = $"Department ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/Department
        // Insert new department
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertDepartment([FromBody] DepartmentInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_InsertDepartment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                var newID = new SqlParameter("@NewDepartmentID", SqlDbType.Int)
                { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Department created successfully.", departmentID = (int)newID.Value });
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
        // PUT: api/Department/{id}
        // Update department
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateDepartment(int id, [FromBody] DepartmentUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_UpdateDepartment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentID", id);
                cmd.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Department updated successfully." });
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
        // DELETE: api/Department/{id}
        // Soft delete department
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteDepartment(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_DeleteDepartment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Department deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER — Map reader to model
        // ─────────────────────────────────────
        private static DepartmentModel MapDepartment(SqlDataReader reader)
        {
            return new DepartmentModel
            {
                DepartmentID = reader["DepartmentID"] != DBNull.Value ? Convert.ToInt32(reader["DepartmentID"]) : 0,
                DepartmentName = reader["DepartmentName"]?.ToString() ?? string.Empty,
                DelInd = reader["DelInd"] != DBNull.Value && Convert.ToBoolean(reader["DelInd"]),
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null,
            };
        }
    }
}