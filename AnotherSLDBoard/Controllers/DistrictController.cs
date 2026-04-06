using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DistrictController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        public class DistrictModel
        {
            public int DistrictID { get; set; }
            public string DistrictName { get; set; } = string.Empty;
            public int? DivisionID { get; set; }
        }

        // GET: api/District
        [HttpGet]
        public IActionResult GetAllDistricts()
        {
            var districts = new List<DistrictModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllDistricts", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    districts.Add(new DistrictModel
                    {
                        DistrictID = Convert.ToInt32(reader["DistrictID"]),
                        DistrictName = reader["DistrictName"].ToString()!,
                        DivisionID = reader["DivisionID"] != DBNull.Value
                            ? Convert.ToInt32(reader["DivisionID"]) : null
                    });
                }
                return Ok(districts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }
    }
}