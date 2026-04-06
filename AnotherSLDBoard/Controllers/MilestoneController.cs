// =============================================
// MILESTONE CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace SarawakLandSurveyNew.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MilestoneController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class MilestoneModel
        {
            public int MilestoneID { get; set; }
            public int? ProjectID { get; set; }
            public int? ParentMilestoneID { get; set; }
            public string MilestoneName { get; set; } = string.Empty;
            public string? Description { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? ActualCompletionDate { get; set; }
            public int? StatusID { get; set; }
            public int? ProgressPercentage { get; set; }
            public string? DocumentationUrl { get; set; }
            public bool? DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class MilestoneInsertModel
        {
            public int? ProjectID { get; set; }
            public int? ParentMilestoneID { get; set; }
            public string MilestoneName { get; set; } = string.Empty;
            public string? Description { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? ActualCompletionDate { get; set; }
            public int? StatusID { get; set; }
            public int? ProgressPercentage { get; set; }
            public string? DocumentationUrl { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class MilestoneUpdateModel : MilestoneInsertModel
        {
            public int MilestoneID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class MilestoneProgressModel
        {
            public int MilestoneID { get; set; }
            public int? StatusID { get; set; }
            public int? ProgressPercentage { get; set; }
            public DateTime? ActualCompletionDate { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        // ─────────────────────────────────────
        // GET: api/Milestone/project/{projectId}
        // Get all milestones for a project
        // ─────────────────────────────────────
        [HttpGet("project/{projectId}")]
        public IActionResult GetMilestonesByProjectID(int projectId)
        {
            var milestones = new List<MilestoneModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetMilestonesByProjectID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", projectId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    milestones.Add(MapMilestone(reader));

                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Milestone/{id}
        // Get milestone by ID
        // ─────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetMilestoneByID(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetMilestoneByID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MilestoneID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(MapMilestone(reader));

                return NotFound(new { message = $"Milestone ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Milestone/{id}/subtasks
        // Get sub-milestones by parent ID
        // ─────────────────────────────────────
        [HttpGet("{id}/subtasks")]
        public IActionResult GetSubMilestones(int id)
        {
            var milestones = new List<MilestoneModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetSubMilestones", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ParentMilestoneID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    milestones.Add(MapMilestone(reader));

                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Milestone/overdue
        // Get overdue milestones
        // ─────────────────────────────────────
        [HttpGet("overdue")]
        public IActionResult GetOverdueMilestones([FromQuery] int? projectId)
        {
            var milestones = new List<object>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetOverdueMilestones", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", (object?)projectId ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    milestones.Add(new
                    {
                        MilestoneID = reader["MilestoneID"],
                        ProjectID = reader["ProjectID"],
                        MilestoneName = reader["MilestoneName"],
                        DueDate = reader["DueDate"],
                        StatusID = reader["StatusID"],
                        ProgressPercentage = reader["ProgressPercentage"],
                        DaysOverdue = reader["DaysOverdue"]
                    });
                }
                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Milestone/upcoming
        // Get upcoming milestones
        // ─────────────────────────────────────
        [HttpGet("upcoming")]
        public IActionResult GetUpcomingMilestones(
            [FromQuery] int daysAhead = 30,
            [FromQuery] int? projectId = null)
        {
            var milestones = new List<object>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetUpcomingMilestones", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DaysAhead", daysAhead);
                cmd.Parameters.AddWithValue("@ProjectID", (object?)projectId ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    milestones.Add(new
                    {
                        MilestoneID = reader["MilestoneID"],
                        ProjectID = reader["ProjectID"],
                        MilestoneName = reader["MilestoneName"],
                        StartDate = reader["StartDate"],
                        DueDate = reader["DueDate"],
                        StatusID = reader["StatusID"],
                        ProgressPercentage = reader["ProgressPercentage"],
                        DaysRemaining = reader["DaysRemaining"]
                    });
                }
                return Ok(milestones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Milestone/project/{projectId}/summary
        // Get milestone progress summary
        // ─────────────────────────────────────
        [HttpGet("project/{projectId}/summary")]
        public IActionResult GetMilestoneProgressSummary(int projectId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetMilestoneProgressSummary", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", projectId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Ok(new
                    {
                        ProjectID = reader["ProjectID"],
                        TotalMilestones = reader["TotalMilestones"],
                        Completed = reader["Completed"],
                        InProgress = reader["InProgress"],
                        NotStarted = reader["NotStarted"],
                        Cancelled = reader["Cancelled"],
                        Overdue = reader["Overdue"],
                        AvgProgressPct = reader["AvgProgressPct"]
                    });
                }
                return NotFound(new { message = $"No milestones found for Project ID {projectId}." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/Milestone
        // Insert new milestone
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertMilestone([FromBody] MilestoneInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_InsertMilestone", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentMilestoneID", (object?)model.ParentMilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneName", model.MilestoneName);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", (object?)model.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DueDate", model.DueDate);
                cmd.Parameters.AddWithValue("@ActualCompletionDate", (object?)model.ActualCompletionDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProgressPercentage", (object?)model.ProgressPercentage ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DocumentationUrl", (object?)model.DocumentationUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                var newID = new SqlParameter("@NewMilestoneID", SqlDbType.Int)
                { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Milestone created successfully.", milestoneID = (int)newID.Value });
            }
            catch (SqlException ex) when (ex.Message.Contains("cannot"))
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/Milestone/{id}
        // Update milestone
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateMilestone(int id, [FromBody] MilestoneUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_UpdateMilestone", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MilestoneID", id);
                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentMilestoneID", (object?)model.ParentMilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneName", model.MilestoneName);
                cmd.Parameters.AddWithValue("@Description", (object?)model.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", (object?)model.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DueDate", model.DueDate);
                cmd.Parameters.AddWithValue("@ActualCompletionDate", (object?)model.ActualCompletionDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProgressPercentage", (object?)model.ProgressPercentage ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DocumentationUrl", (object?)model.DocumentationUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Milestone updated successfully." });
            }
            catch (SqlException ex) when (ex.Message.Contains("cannot"))
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/Milestone/{id}/progress
        // Update milestone progress and status
        // ─────────────────────────────────────
        [HttpPut("{id}/progress")]
        public IActionResult UpdateMilestoneProgress(int id, [FromBody] MilestoneProgressModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_UpdateMilestoneProgress", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MilestoneID", id);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ProgressPercentage", (object?)model.ProgressPercentage ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ActualCompletionDate", (object?)model.ActualCompletionDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Milestone progress updated successfully." });
            }
            catch (SqlException ex) when (ex.Message.Contains("cannot"))
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/Milestone/{id}
        // Soft delete milestone
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteMilestone(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_DeleteMilestone", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MilestoneID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Milestone deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER — Map reader to model
        // ─────────────────────────────────────
        private static MilestoneModel MapMilestone(SqlDataReader reader)
        {
            return new MilestoneModel
            {
                MilestoneID = reader["MilestoneID"] != DBNull.Value ? Convert.ToInt32(reader["MilestoneID"]) : 0,
                ProjectID = reader["ProjectID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectID"]) : null,
                ParentMilestoneID = reader["ParentMilestoneID"] != DBNull.Value ? Convert.ToInt32(reader["ParentMilestoneID"]) : null,
                MilestoneName = reader["MilestoneName"]?.ToString() ?? string.Empty,
                Description = reader["Description"]?.ToString(),
                StartDate = reader["StartDate"] != DBNull.Value ? Convert.ToDateTime(reader["StartDate"]) : null,
                DueDate = Convert.ToDateTime(reader["DueDate"]),
                ActualCompletionDate = reader["ActualCompletionDate"] != DBNull.Value ? Convert.ToDateTime(reader["ActualCompletionDate"]) : null,
                StatusID = reader["StatusID"] != DBNull.Value ? Convert.ToInt32(reader["StatusID"]) : null,
                ProgressPercentage = reader["ProgressPercentage"] != DBNull.Value ? Convert.ToInt32(reader["ProgressPercentage"]) : null,
                DocumentationUrl = reader["DocumentationUrl"]?.ToString(),
                DelInd = reader["DelInd"] != DBNull.Value ? Convert.ToBoolean(reader["DelInd"]) : null,
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null
            };
        }
    }
}