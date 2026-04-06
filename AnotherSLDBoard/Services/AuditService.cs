// Services/AuditService.cs
using Microsoft.Data.SqlClient;
using System.Data;

namespace AnotherSLDBoard.Services
{
    public class AuditService(IConfiguration configuration, IHttpContextAccessor httpContext)
    {
        private readonly string _connectionString =
            configuration.GetConnectionString("DefaultConnection")!;

        public void Log(
            SqlConnection conn,
            string tableName,
            int recordID,
            string action,
            int? changedBy,
            string? fieldName = null,
            string? oldValue = null,
            string? newValue = null)
        {
            var ipAddress = httpContext.HttpContext?.Connection.RemoteIpAddress?.ToString();
            var sessionID = httpContext.HttpContext?.Request.Headers["X-Session-ID"].ToString();

            using var cmd = new SqlCommand(@"
                INSERT INTO T_AuditLogs 
                    (TableName, RecordID, Action, FieldName, OldValue, NewValue, 
                     ChangedBy, ChangedDate, IPAddress, SessionID)
                VALUES 
                    (@TableName, @RecordID, @Action, @FieldName, @OldValue, @NewValue,
                     @ChangedBy, GETUTCDATE(), @IPAddress, @SessionID)", conn);

            cmd.Parameters.AddWithValue("@TableName", tableName);
            cmd.Parameters.AddWithValue("@RecordID", recordID);
            cmd.Parameters.AddWithValue("@Action", action);
            cmd.Parameters.AddWithValue("@FieldName", (object?)fieldName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OldValue", (object?)oldValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@NewValue", (object?)newValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ChangedBy", (object?)changedBy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IPAddress", (object?)ipAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SessionID", (object?)sessionID ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void LogLogin(int userID, string action, bool isSuccess)
        {
            var ipAddress = httpContext.HttpContext?.Connection.RemoteIpAddress?.ToString();
            var userAgent = httpContext.HttpContext?.Request.Headers["User-Agent"].ToString();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(@"
                INSERT INTO T_LoginAudit 
                    (UserID, Action, IPAddress, UserAgent, AttemptDate, IsSuccess)
                VALUES 
                    (@UserID, @Action, @IPAddress, @UserAgent, GETUTCDATE(), @IsSuccess)", conn);

            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@Action", action);
            cmd.Parameters.AddWithValue("@IPAddress", (object?)ipAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserAgent", (object?)userAgent ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsSuccess", isSuccess);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}