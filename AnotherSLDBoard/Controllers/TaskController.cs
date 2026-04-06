// =============================================
// TASK CONTROLLER
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers  // ← fixed namespace
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController(IConfiguration configuration) : ControllerBase
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class TaskModel
        {
            public int TaskID { get; set; }
            public int? ProjectID { get; set; }
            public int? MilestoneID { get; set; }
            public int? ParentTaskID { get; set; }
            public string TaskName { get; set; } = string.Empty;
            public string? TaskDescription { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? DueDate { get; set; }
            public int? StatusID { get; set; }
            public int? PriorityID { get; set; }
            public int? AssigneeID { get; set; }
            public bool? DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
            public int? LastModifiedBy { get; set; }
            public DateTime? LastModifiedDate { get; set; }
        }

        public class TaskInsertModel
        {
            public int? ProjectID { get; set; }
            public int? MilestoneID { get; set; }
            public int? ParentTaskID { get; set; }
            public string TaskName { get; set; } = string.Empty;
            public string? TaskDescription { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? DueDate { get; set; }
            public int? StatusID { get; set; }
            public int? PriorityID { get; set; }
            public int? AssigneeID { get; set; }
            public int? CreatedBy { get; set; }
        }

        public class TaskUpdateModel : TaskInsertModel
        {
            public int TaskID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class TaskStatusModel
        {
            public int TaskID { get; set; }
            public int? StatusID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class TaskReassignModel
        {
            public int TaskID { get; set; }
            public int AssigneeID { get; set; }
            public int? LastModifiedBy { get; set; }
        }

        public class TaskSearchModel
        {
            public int? ProjectID { get; set; }
            public int? MilestoneID { get; set; }
            public int? AssigneeID { get; set; }
            public int? StatusID { get; set; }
            public int? PriorityID { get; set; }
        }

        // ─────────────────────────────────────
        // GET: api/Task/project/{projectId}
        // ─────────────────────────────────────
        [HttpGet("project/{projectId}")]
        public IActionResult GetTasksByProjectID(int projectId)
        {
            var tasks = new List<TaskModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetTasksByProjectID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", projectId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    tasks.Add(MapTask(reader));

                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Task/milestone/{milestoneId}
        // ─────────────────────────────────────
        [HttpGet("milestone/{milestoneId}")]
        public IActionResult GetTasksByMilestoneID(int milestoneId)
        {
            var tasks = new List<TaskModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetTasksByMilestoneID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MilestoneID", milestoneId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    tasks.Add(MapTask(reader));

                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Task/{id}
        // ─────────────────────────────────────
        [HttpGet("{id}")]
        public IActionResult GetTaskByID(int id)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetTaskByID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TaskID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                    return Ok(MapTask(reader));

                return NotFound(new { message = $"Task ID {id} not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Task/{id}/subtasks
        // ─────────────────────────────────────
        [HttpGet("{id}/subtasks")]
        public IActionResult GetSubTasksByParentID(int id)
        {
            var tasks = new List<TaskModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetSubTasksByParentID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ParentTaskID", id);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    tasks.Add(MapTask(reader));

                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Task/assignee/{assigneeId}
        // ─────────────────────────────────────
        [HttpGet("assignee/{assigneeId}")]
        public IActionResult GetTasksByAssigneeID(int assigneeId)
        {
            var tasks = new List<TaskModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetTasksByAssigneeID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AssigneeID", assigneeId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    tasks.Add(MapTask(reader));

                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Task/overdue
        // ─────────────────────────────────────
        [HttpGet("overdue")]
        public IActionResult GetOverdueTasks(
            [FromQuery] int? projectId = null,
            [FromQuery] int? assigneeId = null)
        {
            var tasks = new List<object>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetOverdueTasks", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", (object?)projectId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AssigneeID", (object?)assigneeId ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    tasks.Add(new
                    {
                        TaskID = reader["TaskID"],
                        ProjectID = reader["ProjectID"],
                        MilestoneID = reader["MilestoneID"],
                        TaskName = reader["TaskName"],
                        DueDate = reader["DueDate"],
                        StatusID = reader["StatusID"],
                        PriorityID = reader["PriorityID"],
                        AssigneeID = reader["AssigneeID"],
                        DaysOverdue = reader["DaysOverdue"]
                    });
                }
                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Task/project/{projectId}/summary
        // ─────────────────────────────────────
        [HttpGet("project/{projectId}/summary")]
        public IActionResult GetTaskSummaryByProject(int projectId)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetTaskSummaryByProject", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProjectID", projectId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return Ok(new
                    {
                        ProjectID = reader["ProjectID"],
                        TotalTasks = reader["TotalTasks"],
                        Completed = reader["Completed"],
                        InProgress = reader["InProgress"],
                        NotStarted = reader["NotStarted"],
                        Cancelled = reader["Cancelled"],
                        Overdue = reader["Overdue"],
                        ParentTasks = reader["ParentTasks"],
                        SubTasks = reader["SubTasks"]
                    });
                }
                return NotFound(new { message = $"No tasks found for Project ID {projectId}." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/Task/search
        // ─────────────────────────────────────
        [HttpPost("search")]
        public IActionResult SearchTasks([FromBody] TaskSearchModel model)
        {
            var tasks = new List<TaskModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);

                // Build dynamic query based on provided filters
                var sql = "SELECT * FROM T_Tasks WHERE DelInd = 0";
                if (model.ProjectID.HasValue) sql += " AND ProjectID = @ProjectID";
                if (model.MilestoneID.HasValue) sql += " AND MilestoneID = @MilestoneID";
                if (model.AssigneeID.HasValue) sql += " AND AssigneeID = @AssigneeID";
                if (model.StatusID.HasValue) sql += " AND StatusID = @StatusID";
                if (model.PriorityID.HasValue) sql += " AND PriorityID = @PriorityID";
                sql += " ORDER BY CreatedDate DESC";

                using var cmd = new SqlCommand(sql, conn);
                if (model.ProjectID.HasValue) cmd.Parameters.AddWithValue("@ProjectID", model.ProjectID);
                if (model.MilestoneID.HasValue) cmd.Parameters.AddWithValue("@MilestoneID", model.MilestoneID);
                if (model.AssigneeID.HasValue) cmd.Parameters.AddWithValue("@AssigneeID", model.AssigneeID);
                if (model.StatusID.HasValue) cmd.Parameters.AddWithValue("@StatusID", model.StatusID);
                if (model.PriorityID.HasValue) cmd.Parameters.AddWithValue("@PriorityID", model.PriorityID);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    tasks.Add(MapTask(reader));

                return Ok(tasks);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/Task
        // ─────────────────────────────────────
        [HttpPost]
        public IActionResult InsertTask([FromBody] TaskInsertModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_InsertTask", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneID", (object?)model.MilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentTaskID", (object?)model.ParentTaskID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TaskName", model.TaskName);
                cmd.Parameters.AddWithValue("@TaskDescription", (object?)model.TaskDescription ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", (object?)model.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DueDate", (object?)model.DueDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PriorityID", (object?)model.PriorityID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AssigneeID", (object?)model.AssigneeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)model.CreatedBy ?? DBNull.Value);

                var newID = new SqlParameter("@NewTaskID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(newID);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Task created successfully.", taskID = (int)newID.Value });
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
        // PUT: api/Task/{id}
        // ─────────────────────────────────────
        [HttpPut("{id}")]
        public IActionResult UpdateTask(int id, [FromBody] TaskUpdateModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_UpdateTask", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TaskID", id);
                cmd.Parameters.AddWithValue("@ProjectID", (object?)model.ProjectID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MilestoneID", (object?)model.MilestoneID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ParentTaskID", (object?)model.ParentTaskID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TaskName", model.TaskName);
                cmd.Parameters.AddWithValue("@TaskDescription", (object?)model.TaskDescription ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StartDate", (object?)model.StartDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DueDate", (object?)model.DueDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PriorityID", (object?)model.PriorityID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@AssigneeID", (object?)model.AssigneeID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Task updated successfully." });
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
        // PUT: api/Task/{id}/status
        // ─────────────────────────────────────
        [HttpPut("{id}/status")]
        public IActionResult UpdateTaskStatus(int id, [FromBody] TaskStatusModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_UpdateTaskStatus", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TaskID", id);
                cmd.Parameters.AddWithValue("@StatusID", (object?)model.StatusID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Task status updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PUT: api/Task/{id}/reassign
        // ─────────────────────────────────────
        [HttpPut("{id}/reassign")]
        public IActionResult ReassignTask(int id, [FromBody] TaskReassignModel model)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_ReassignTask", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TaskID", id);
                cmd.Parameters.AddWithValue("@AssigneeID", model.AssigneeID);
                cmd.Parameters.AddWithValue("@LastModifiedBy", (object?)model.LastModifiedBy ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Task reassigned successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/Task/{id}
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteTask(int id, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_DeleteTask", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TaskID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", (object?)deletedBy ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var success = Convert.ToInt32(reader["Success"]);
                    return success == 1
                        ? Ok(new { message = reader["Message"].ToString() })
                        : BadRequest(new { message = reader["Message"].ToString() });
                }

                return Ok(new { message = "Task deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/Task/project/{projectId}/hard
        // ─────────────────────────────────────
        [HttpDelete("project/{projectId}/hard")]
        public IActionResult HardDeleteProjectTasks(int projectId, [FromQuery] int? deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                conn.Open();

                using var transaction = conn.BeginTransaction();
                try
                {
                    using var cmd = new SqlCommand("usp_HardDeleteProjectTasks", conn, transaction);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProjectID", projectId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    transaction.Commit();

                    return Ok(new
                    {
                        message = $"All tasks for project {projectId} have been permanently deleted.",
                        projectId,
                        tasksDeleted = rowsAffected
                    });
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER
        // ─────────────────────────────────────
        private static TaskModel MapTask(SqlDataReader reader)
        {
            return new TaskModel
            {
                TaskID = reader["TaskID"] != DBNull.Value ? Convert.ToInt32(reader["TaskID"]) : 0,
                ProjectID = reader["ProjectID"] != DBNull.Value ? Convert.ToInt32(reader["ProjectID"]) : null,
                MilestoneID = reader["MilestoneID"] != DBNull.Value ? Convert.ToInt32(reader["MilestoneID"]) : null,
                ParentTaskID = reader["ParentTaskID"] != DBNull.Value ? Convert.ToInt32(reader["ParentTaskID"]) : null,
                TaskName = reader["TaskName"]?.ToString() ?? string.Empty,
                TaskDescription = reader["TaskDescription"]?.ToString(),
                StartDate = reader["StartDate"] != DBNull.Value ? Convert.ToDateTime(reader["StartDate"]) : null,
                DueDate = reader["DueDate"] != DBNull.Value ? Convert.ToDateTime(reader["DueDate"]) : null,
                StatusID = reader["StatusID"] != DBNull.Value ? Convert.ToInt32(reader["StatusID"]) : null,
                PriorityID = reader["PriorityID"] != DBNull.Value ? Convert.ToInt32(reader["PriorityID"]) : null,
                AssigneeID = reader["AssigneeID"] != DBNull.Value ? Convert.ToInt32(reader["AssigneeID"]) : null,
                DelInd = reader["DelInd"] != DBNull.Value ? Convert.ToBoolean(reader["DelInd"]) : null,
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? Convert.ToInt32(reader["CreatedBy"]) : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? Convert.ToDateTime(reader["CreatedDate"]) : null,
                LastModifiedBy = reader["LastModifiedBy"] != DBNull.Value ? Convert.ToInt32(reader["LastModifiedBy"]) : null,
                LastModifiedDate = reader["LastModifiedDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastModifiedDate"]) : null
            };
        }
    }
}