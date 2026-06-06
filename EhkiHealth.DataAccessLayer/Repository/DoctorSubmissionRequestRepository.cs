using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class DoctorSubmissionRequestRepository
        : IDoctorSubmissionRequestRepository
    {
        private readonly string _connectionString;

        public DoctorSubmissionRequestRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection is missing.");
        }
        public async Task<int> CreateSubmissionRequestAsync(
            CreateDoctorSubmissionRequestDTO dto)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                INSERT INTO doctor_submission_requests
                (
                    doctor_id,
                    request_type,
                    status,
                    review_notes,
                    submitted_at
                )
                VALUES
                (
                    @DoctorId,
                    @RequestType,
                    'pending',
                    @ReviewNotes,
                    GETDATE()
                );

                SELECT SCOPE_IDENTITY();
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@DoctorId",
                dto.DoctorId);

            command.Parameters.AddWithValue(
                "@RequestType",
                dto.RequestType);

            command.Parameters.AddWithValue(
                "@ReviewNotes",
                (object?)dto.ReviewNotes ?? DBNull.Value);

            await connection.OpenAsync();

            object result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<DoctorSubmissionRequestDTO?> GetByIdAsync(
            int requestId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                SELECT *
                FROM doctor_submission_requests
                WHERE request_id = @RequestId
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@RequestId",
                requestId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new DoctorSubmissionRequestDTO
                {
                    RequestId = Convert.ToInt32(reader["request_id"]),
                    DoctorId = Convert.ToInt32(reader["doctor_id"]),
                    RequestType = reader["request_type"].ToString(),
                    Status = reader["status"].ToString(),
                    ReviewNotes = reader["review_notes"]?.ToString(),
                    SubmittedAt = Convert.ToDateTime(reader["submitted_at"]),
                    ReviewedAt = reader["reviewed_at"] as DateTime?,
                    ApprovedByAdminId = reader["approved_by_admin_id"] as int?
                };
            }

            return null;
        }

        public async Task<List<DoctorSubmissionRequestDTO>> GetAllAsync()
        {
            List<DoctorSubmissionRequestDTO> requests = new();

            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                SELECT *
                FROM doctor_submission_requests
                ORDER BY submitted_at DESC
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                requests.Add(new DoctorSubmissionRequestDTO
                {
                    RequestId = Convert.ToInt32(reader["request_id"]),
                    DoctorId = Convert.ToInt32(reader["doctor_id"]),
                    RequestType = reader["request_type"].ToString(),
                    Status = reader["status"].ToString(),
                    ReviewNotes = reader["review_notes"]?.ToString(),
                    SubmittedAt = Convert.ToDateTime(reader["submitted_at"])
                });
            }

            return requests;
        }

        public async Task<List<DoctorSubmissionRequestDTO>>
            GetByDoctorIdAsync(int doctorId)
        {
            List<DoctorSubmissionRequestDTO> requests = new();

            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                SELECT *
                FROM doctor_submission_requests
                WHERE doctor_id = @DoctorId
                ORDER BY submitted_at DESC
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@DoctorId",
                doctorId);

            await connection.OpenAsync();

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                requests.Add(new DoctorSubmissionRequestDTO
                {
                    RequestId = Convert.ToInt32(reader["request_id"]),
                    DoctorId = Convert.ToInt32(reader["doctor_id"]),
                    RequestType = reader["request_type"].ToString(),
                    Status = reader["status"].ToString(),
                    ReviewNotes = reader["review_notes"]?.ToString(),
                    SubmittedAt = Convert.ToDateTime(reader["submitted_at"])
                });
            }

            return requests;
        }

        public async Task<bool> ReviewRequestAsync(
            int requestId,
            ReviewDoctorSubmissionRequestDTO dto)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
                UPDATE doctor_submission_requests
                SET
                    status = @Status,
                    review_notes = @ReviewNotes,
                    reviewed_at = GETDATE(),
                    approved_by_admin_id = @ApprovedByAdminId
                WHERE request_id = @RequestId
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Status",
                dto.Status);

            command.Parameters.AddWithValue(
                "@ReviewNotes",
                (object?)dto.ReviewNotes ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@ApprovedByAdminId",
                (object?)dto.ApprovedByAdminId ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@RequestId",
                requestId);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }
}