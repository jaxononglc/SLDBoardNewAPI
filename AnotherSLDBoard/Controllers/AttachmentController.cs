// =============================================
// ATTACHMENT CONTROLLER
// SarawakLandSurveyNew API
// =============================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttachmentController(IConfiguration configuration, IWebHostEnvironment env) : ControllerBase
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        private readonly string _uploadsFolder = Path.Combine(env.ContentRootPath, "wwwroot", "uploads");

        // ─────────────────────────────────────
        // MODELS
        // ─────────────────────────────────────

        public class AttachmentModel
        {
            public int AttachmentID { get; set; }
            public string AttachmentURL { get; set; } = string.Empty;
            public string FileName { get; set; } = string.Empty;
            public string? FileType { get; set; }
            public int? FileSize { get; set; }
            public int? UserID { get; set; }
            public int? TypeID { get; set; }
            public int? CommonID { get; set; }
            public int? CommentID { get; set; }  // ← New
            public bool? DelInd { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? CreatedDate { get; set; }
        }

        public class AttachmentTypeModel
        {
            public int TypeID { get; set; }
            public string TypeName { get; set; } = string.Empty;
        }

        // ─────────────────────────────────────
        // GET: api/Attachment/common/{commonId}
        // Get all files for a specific Project/Task/Milestone
        // ─────────────────────────────────────
        [HttpGet("common/{commonId}")]
        public IActionResult GetAttachmentsByCommonID(int commonId, [FromQuery] int? typeId)
        {
            var list = new List<AttachmentModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAttachmentsByCommonID", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CommonID", commonId);
                cmd.Parameters.AddWithValue("@TypeID", (object?)typeId ?? DBNull.Value);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(MapAttachment(reader));

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving attachments.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // GET: api/Attachment/comment/{commentId}
        // Get all files for a specific Comment     ← New
        // ─────────────────────────────────────
        [HttpGet("comment/{commentId}")]
        public IActionResult GetAttachmentsByCommentID(int commentId)
        {
            var list = new List<AttachmentModel>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand(
                    "SELECT * FROM T_Attachments WHERE CommentID = @CommentID AND DelInd = 0", conn);
                cmd.Parameters.AddWithValue("@CommentID", commentId);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                    list.Add(MapAttachment(reader));

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving attachments.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // POST: api/Attachment/upload
        // Upload a physical file and save metadata
        // ─────────────────────────────────────
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile(
            [FromForm] IFormFile file,
            [FromForm] int? userId,
            [FromForm] int? typeId,
            [FromForm] int? commonId,
            [FromForm] int? commentId)  // ← New
        {
            if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

            try
            {
                // 1. Save File to Disk
                if (!Directory.Exists(_uploadsFolder)) Directory.CreateDirectory(_uploadsFolder);

                string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
                string filePath = Path.Combine(_uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    await file.CopyToAsync(stream);

                // 2. Save to Database
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_InsertAttachment", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AttachmentURL", $"/uploads/{uniqueFileName}");
                cmd.Parameters.AddWithValue("@FileName", file.FileName);
                cmd.Parameters.AddWithValue("@FileType", Path.GetExtension(file.FileName));
                cmd.Parameters.AddWithValue("@FileSize", (int)file.Length);
                cmd.Parameters.AddWithValue("@UserID", (object?)userId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TypeID", (object?)typeId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CommonID", (object?)commonId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CommentID", (object?)commentId ?? DBNull.Value);  // ← New
                cmd.Parameters.AddWithValue("@CreatedBy", (object?)userId ?? DBNull.Value);

                var outputId = new SqlParameter("@NewAttachmentID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outputId);

                conn.Open();
                await cmd.ExecuteNonQueryAsync();

                return Ok(new { message = "File uploaded successfully.", attachmentId = outputId.Value });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Upload failed.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // DELETE: api/Attachment/{id}
        // ─────────────────────────────────────
        [HttpDelete("{id}")]
        public IActionResult DeleteAttachment(int id, [FromQuery] int deletedBy)
        {
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_DeleteAttachment", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AttachmentID", id);
                cmd.Parameters.AddWithValue("@DeletedBy", deletedBy);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Ok(new { message = "Attachment deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Delete failed.", error = ex.Message });
            }
        }

        // ─────────────────────────────────────
        // PRIVATE HELPER — Map reader to model
        // ─────────────────────────────────────
        private static AttachmentModel MapAttachment(SqlDataReader reader)
        {
            return new AttachmentModel
            {
                AttachmentID = (int)reader["AttachmentID"],
                AttachmentURL = reader["AttachmentURL"].ToString()!,
                FileName = reader["FileName"].ToString()!,
                FileType = reader["FileType"]?.ToString(),
                FileSize = reader["FileSize"] != DBNull.Value ? (int)reader["FileSize"] : null,
                UserID = reader["UserID"] != DBNull.Value ? (int)reader["UserID"] : null,
                TypeID = reader["TypeID"] != DBNull.Value ? (int)reader["TypeID"] : null,
                CommonID = reader["CommonID"] != DBNull.Value ? (int)reader["CommonID"] : null,
                CommentID = reader["CommentID"] != DBNull.Value ? (int)reader["CommentID"] : null,  // ← New
                DelInd = reader["DelInd"] != DBNull.Value ? Convert.ToBoolean(reader["DelInd"]) : null,
                CreatedBy = reader["CreatedBy"] != DBNull.Value ? (int)reader["CreatedBy"] : null,
                CreatedDate = reader["CreatedDate"] != DBNull.Value ? (DateTime)reader["CreatedDate"] : null
            };
        }
    }
}