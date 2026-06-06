using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;



namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class DoctorReviewRepository : IDoctorReviewRepository
    {
        private readonly string _connectionString;

        public DoctorReviewRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection is missing.");
        }

        public async Task<int> AddReviewAsync(CreateDoctorReviewDTO dto)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            INSERT INTO doctor_reviews (doctor_id, patient_id, rating, comment, created_at)
            VALUES (@DoctorId, @PatientId, @Rating, @Comment, GETDATE());

            SELECT SCOPE_IDENTITY();
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorId", dto.DoctorId);
                    command.Parameters.AddWithValue("@PatientId", dto.PatientId);
                    command.Parameters.AddWithValue("@Rating", dto.Rating);
                    command.Parameters.AddWithValue("@Comment", dto.Comment);

                    await connection.OpenAsync();

                    var result = await command.ExecuteScalarAsync();

                    return Convert.ToInt32(result);
                }
            }
        }


        public async Task<IEnumerable<DoctorReviewDTO>> GetDoctorReviewsAsync(int doctorId)
        {
            List<DoctorReviewDTO> list = new();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT r.review_id, r.patient_id, r.rating, r.comment, r.created_at, p.full_name
            FROM doctor_reviews r
            JOIN patients p ON r.patient_id = p.patient_id
            WHERE r.doctor_id = @DoctorId
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorId", doctorId);

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            list.Add(new DoctorReviewDTO
                            {
                                ReviewId = Convert.ToInt32(reader["review_id"]),
                                PatientId = Convert.ToInt32(reader["patient_id"]),
                                PatientName = reader["full_name"].ToString(),
                                Rating = Convert.ToInt32(reader["rating"]),
                                Comment = reader["comment"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["created_at"])
                            });
                        }
                    }
                }
            }

            return list;
        }



        public async Task<double> GetAverageRatingAsync(int doctorId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT AVG(CAST(rating AS FLOAT))
            FROM doctor_reviews
            WHERE doctor_id = @DoctorId
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorId", doctorId);

                    await connection.OpenAsync();

                    var result = await command.ExecuteScalarAsync();

                    return result != DBNull.Value ? Convert.ToDouble(result) : 0;
                }
            }
        }









        public async Task<bool> HasPatientReviewedAsync(int doctorId, int patientId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT 1
            FROM doctor_reviews
            WHERE doctor_id = @DoctorId AND patient_id = @PatientId
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@DoctorId", doctorId);
                    command.Parameters.AddWithValue("@PatientId", patientId);

                    await connection.OpenAsync();

                    var result = await command.ExecuteScalarAsync();

                    return result != null;
                }
            }
        }

        //هاذ الحذف بس مش لازمني هسا

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
            DELETE FROM doctor_reviews
            WHERE review_id = @ReviewId
        ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ReviewId", reviewId);

                    await connection.OpenAsync();

                    int rows = await command.ExecuteNonQueryAsync();

                    return rows > 0;
                }
            }
        }

    }
}