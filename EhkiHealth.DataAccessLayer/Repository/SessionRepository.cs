using Dapper;
using EhkiHealth.BusinessLayer.DTO.Sessions;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repository
{
    public class SessionRepository : ISessionRepository
    {
        private readonly string _connectionString;

        public SessionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<string> CreateIndividualSessionAsync(CreateIndividualSessionDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);

            var sessionId = Guid.NewGuid().ToString();
            var sessionCode = new Random().Next(100000, 999999).ToString();

            var sql = @"
            INSERT INTO sessions
            (
                session_id,
                doctor_id,
                patient_id,
                session_type,
                session_code,
                status,
                duration,
                created_at
            )
            VALUES
            (
                @SessionId,
                @DoctorId,
                @PatientId,
                'Individual',
                @SessionCode,
                'Scheduled',
                @Duration,
                GETDATE()
            );
            ";

            await conn.ExecuteAsync(sql, new
            {
                SessionId = sessionId,
                dto.DoctorId,
                dto.PatientId,
                SessionCode = sessionCode,
                dto.Duration
            });

            return sessionId;
        }

        

        

        public async Task<SessionResponseDTO?> GetSessionByCodeAsync(string sessionCode)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT
                session_id         AS SessionId,
                doctor_id          AS DoctorId,
                patient_id         AS PatientId,
                session_code       AS SessionCode,
                session_type       AS SessionType,
                status             AS Status,
                connection_status  AS ConnectionStatus,
                is_used            AS IsUsed,
                duration           AS Duration,
                expires_at         AS ExpiresAt,
                session_date       AS SessionDate,
                session_time       AS SessionTime,
                started_at         AS StartedAt,
                ended_at           AS EndedAt,
                end_reason         AS EndReason,
                created_at         AS CreatedAt
            FROM sessions
            WHERE session_code = @SessionCode
            ";

            return await conn.QueryFirstOrDefaultAsync<SessionResponseDTO>(
                sql,
                new { SessionCode = sessionCode }
            );
        }

        public async Task<int> StartSessionAsync(string sessionId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            UPDATE sessions
            SET status = 'Active', started_at = GETDATE()
            WHERE session_id = @SessionId
            ";

            return await conn.ExecuteAsync(sql, new { SessionId = sessionId });
        }

        public async Task<int> EndSessionAsync(string sessionId, string reason)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            UPDATE sessions
            SET status = 'Ended', ended_at = GETDATE(), end_reason = @Reason
            WHERE session_id = @SessionId
            ";

            return await conn.ExecuteAsync(sql, new
            {
                SessionId = sessionId,
                Reason = reason
            });
        }
        public async Task<SessionResponseDTO?> GetSessionByIdAsync(string sessionId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
    SELECT
        session_id         AS SessionId,
        doctor_id          AS DoctorId,
        patient_id         AS PatientId,
        session_code       AS SessionCode,
        session_type       AS SessionType,
        status             AS Status,
        connection_status  AS ConnectionStatus,
        is_used            AS IsUsed,
        duration           AS Duration,
        expires_at         AS ExpiresAt,
        session_date       AS SessionDate,
        session_time       AS SessionTime,
        started_at         AS StartedAt,
        ended_at           AS EndedAt,
        end_reason         AS EndReason,
        created_at         AS CreatedAt
    FROM sessions
    WHERE session_id = @SessionId
    ";

            return await conn.QueryFirstOrDefaultAsync<SessionResponseDTO>(
                sql,
                new { SessionId = sessionId }
            );
        }

        public async Task<JoinVoiceSessionResponseDTO?> JoinVoiceSessionAsync(JoinVoiceSessionDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
    SELECT
        session_id   AS SessionId,
        session_code AS SessionCode,
        status       AS Status
    FROM sessions
    WHERE session_id = @SessionId
      AND patient_id = @PatientId
      AND status IN ('Active', 'Scheduled')
    ";

            return await conn.QueryFirstOrDefaultAsync<JoinVoiceSessionResponseDTO>(
                sql,
                new
                {
                    SessionId = dto.SessionId,
                    PatientId = dto.PatientId
                }
            );
        }

        public async Task<List<SessionResponseDTO>> GetSessionsByPatientIdAsync(int patientId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
    SELECT
        s.session_id         AS SessionId,
        s.doctor_id          AS DoctorId,
        s.patient_id         AS PatientId,
        s.session_code       AS SessionCode,
        s.session_type       AS SessionType,
        s.status             AS Status,
        s.connection_status  AS ConnectionStatus,
        s.is_used            AS IsUsed,
        s.duration           AS Duration,
        s.expires_at         AS ExpiresAt,
        s.session_date       AS SessionDate,
        s.session_time       AS SessionTime,
        s.started_at         AS StartedAt,
        s.ended_at           AS EndedAt,
        s.end_reason         AS EndReason,
        s.created_at         AS CreatedAt,

        d.full_name_ar       AS DoctorName,
        d.specialty          AS Specialty,
        d.profile_image      AS DoctorImage

    FROM sessions s
    LEFT JOIN doctors d ON s.doctor_id = d.doctor_id
    WHERE s.patient_id = @PatientId
    ORDER BY s.created_at DESC
    ";

            var result = await conn.QueryAsync<SessionResponseDTO>(
                sql,
                new { PatientId = patientId }
            );

            return result.ToList();
        }

    }


}