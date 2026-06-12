using Dapper;
using EhkiHealth.BusinessLayer.DTO.ChangePassword;
using EhkiHealth.BusinessLayer.DTO.Patient;
using EhkiHealth.DataAccessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repository
{
    public class PatientRepository : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<IEnumerable<PatientDTO>> GetAllAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = "SELECT * FROM patients";

            return await connection.QueryAsync<PatientDTO>(sql);
        }

        public async Task<PatientDTO?> GetByIdAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = "SELECT * FROM patients WHERE patient_id = @id";

            return await connection.QueryFirstOrDefaultAsync<PatientDTO>(sql, new { id });
        }

        public async Task<int> CreateAsync(CreatePatientDTO dto)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                INSERT INTO patients (app_uuid, nickname, avatar, created_at)
                VALUES (@AppUuid, @Nickname, @Avatar, GETDATE());
                SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            return await connection.ExecuteScalarAsync<int>(sql, dto);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDTO dto)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                UPDATE patients
                SET nickname = @Nickname,
                    avatar = @Avatar
                WHERE patient_id = @Id
            ";

            var result = await connection.ExecuteAsync(sql, new
            {
                dto.Nickname,
                dto.Avatar,
                Id = id
            });

            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = "DELETE FROM patients WHERE patient_id = @id";

            var result = await connection.ExecuteAsync(sql, new { id });

            return result > 0;
        }

        public async Task<bool> NicknameExistsAsync(string nickname)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT COUNT(1)
                FROM patients
                WHERE LOWER(LTRIM(RTRIM(nickname))) = LOWER(LTRIM(RTRIM(@Nickname)))
            ";

            var count = await connection.ExecuteScalarAsync<int>(sql, new
            {
                Nickname = nickname
            });

            return count > 0;
        }
        public async Task<bool> ChangePasswordAsync(int patientId, ChangePasswordDTO dto)
        {
            using var connection = new SqlConnection(_connectionString);

            string getPasswordSql = @"
        SELECT password_hash
        FROM patients
        WHERE patient_id = @PatientId
    ";

            var currentHash = await connection.QueryFirstOrDefaultAsync<string>(
                getPasswordSql,
                new { PatientId = patientId }
            );

            if (string.IsNullOrEmpty(currentHash))
                return false;

            bool isCurrentPasswordValid =
                BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, currentHash);

            if (!isCurrentPasswordValid)
                return false;

            string newHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            string updateSql = @"
        UPDATE patients
        SET password_hash = @NewHash
        WHERE patient_id = @PatientId
    ";

            var result = await connection.ExecuteAsync(updateSql, new
            {
                NewHash = newHash,
                PatientId = patientId
            });

            return result > 0;
        }




    }
}