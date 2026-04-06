using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DivisionController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        public class DivisionModel
        {
            public int DivisionID { get; set; }
            public string DivisionName { get; set; } = string.Empty;
        }

        // GET: api/Division
        [HttpGet]
        public IActionResult GetAllDivisions()
        {
            var divisions = new List<DivisionModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllDivisions", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    divisions.Add(new DivisionModel
                    {
                        DivisionID = Convert.ToInt32(reader["DivisionID"]),
                        DivisionName = reader["DivisionName"].ToString()!
                    });
                }
                return Ok(divisions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
    }
}