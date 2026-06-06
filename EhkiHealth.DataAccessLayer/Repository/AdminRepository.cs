using EhkiHealth.BusinessLayer.DTO.Admin;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class AdminRepository : IAdminRepository
    {
        private readonly string _connectionString;

        public AdminRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection is missing.");
        }

        public async Task<AdminDTO?> LoginAsync(AdminLoginDTO dto)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT
                    admin_id,
                    full_name,
                    email,
                    password_hash
                FROM admins
                WHERE email = @Email
            ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", dto.Email);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                string hashedPassword = reader["password_hash"].ToString() ?? "";

                bool isPasswordValid;

                if (hashedPassword.StartsWith("$2a$") || hashedPassword.StartsWith("$2b$") || hashedPassword.StartsWith("$2y$"))
                {
                    isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, hashedPassword);
                }
                else
                {
                    isPasswordValid = dto.Password == hashedPassword;
                }

                if (!isPasswordValid)
                    return null;

                return new AdminDTO
                {
                    AdminId = Convert.ToInt32(reader["admin_id"]),
                    FullName = reader["full_name"].ToString() ?? "",
                    Email = reader["email"].ToString() ?? ""
                };
            }

            return null;
        }

        public async Task<AdminDashboardStatsDTO> GetDashboardStatsAsync()
        {
            using SqlConnection connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var stats = new AdminDashboardStatsDTO();

            async Task<int> CountAsync(string query)
            {
                using SqlCommand command = new SqlCommand(query, connection);
                object? result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }

            stats.PendingArticlesCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'article'
      AND LTRIM(RTRIM(LOWER(status))) = 'pending'
");

            stats.ApprovedArticlesCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'article'
      AND LTRIM(RTRIM(LOWER(status))) IN ('approved', 'published')
");

            stats.RejectedArticlesCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'article'
      AND LTRIM(RTRIM(LOWER(status))) = 'rejected'
");

            stats.PendingCoursesCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'course'
      AND LTRIM(RTRIM(LOWER(status))) = 'pending'
");

            stats.ApprovedCoursesCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'course'
      AND LTRIM(RTRIM(LOWER(status))) IN ('approved', 'published')
");

            stats.RejectedCoursesCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'course'
      AND LTRIM(RTRIM(LOWER(status))) = 'rejected'
");

            stats.PendingTreatmentPlansCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'treatment_plan'
      AND LTRIM(RTRIM(LOWER(status))) = 'pending'
");

            stats.ApprovedTreatmentPlansCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'treatment_plan'
      AND LTRIM(RTRIM(LOWER(status))) IN ('approved', 'published')
");

            stats.RejectedTreatmentPlansCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_submission_requests
    WHERE request_type = 'treatment_plan'
      AND LTRIM(RTRIM(LOWER(status))) = 'rejected'
");
            stats.PendingDoctorRequestsCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_registration_requests
    WHERE LTRIM(RTRIM(LOWER(request_status))) = 'pending'
");

            stats.ApprovedDoctorRequestsCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_registration_requests
    WHERE LTRIM(RTRIM(LOWER(request_status))) = 'approved'
");

            stats.RejectedDoctorRequestsCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctor_registration_requests
    WHERE LTRIM(RTRIM(LOWER(request_status))) = 'rejected'
");
            stats.DoctorsCount = await CountAsync(@"
    SELECT COUNT(*)
    FROM doctors
");

            string rejectedQuery = @"
    SELECT TOP 10 *
    FROM
    (
        SELECT
            request_id AS id,
            'doctor' AS type,
            full_name_ar AS title,
            review_notes AS reason,
            reviewed_at AS rejected_at
        FROM doctor_registration_requests
        WHERE request_status = 'rejected'

        UNION ALL

        SELECT
            request_id AS id,
            request_type AS type,
            request_type AS title,
            review_notes AS reason,
            reviewed_at AS rejected_at
        FROM doctor_submission_requests
        WHERE status = 'rejected'
    ) AS rejected_results
    ORDER BY rejected_at DESC
";

            using SqlCommand rejectedCommand = new SqlCommand(rejectedQuery, connection);
            using SqlDataReader reader = await rejectedCommand.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                stats.RejectedItems.Add(new RejectedItemDTO
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Type = reader["type"].ToString() ?? "",
                    Title = reader["title"].ToString() ?? "",
                    Reason = reader["reason"] == DBNull.Value ? "" : reader["reason"].ToString() ?? "",
                    RejectedAt = reader["rejected_at"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["rejected_at"])
                });
            }

            return stats;
        }
    }
}