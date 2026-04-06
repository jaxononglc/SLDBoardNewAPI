using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatusController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        public class StatusModel
        {
            public int StatusID { get; set; }
            public string StatusName { get; set; } = string.Empty;
        }

        [HttpGet]
        public IActionResult GetAllStatuses()
        {
            var statuses = new List<StatusModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllStatuses", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    statuses.Add(new StatusModel
                    {
                        StatusID = Convert.ToInt32(reader["StatusID"]),
                        StatusName = reader["StatusName"].ToString()!
                    });
                }
                return Ok(statuses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
    }
}