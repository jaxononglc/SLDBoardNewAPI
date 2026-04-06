using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PriorityController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        public class PriorityModel
        {
            public int PriorityID { get; set; }
            public string PriorityName { get; set; } = string.Empty;
        }

        [HttpGet]
        public IActionResult GetAllPriorities()
        {
            var priorities = new List<PriorityModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllPriorities", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    priorities.Add(new PriorityModel
                    {
                        PriorityID = Convert.ToInt32(reader["PriorityID"]),
                        PriorityName = reader["PriorityName"].ToString()!
                    });
                }
                return Ok(priorities);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
    }
}