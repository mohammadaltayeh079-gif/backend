using Dapper;
using EhkiHealth.BusinessLayer.DTO.TreatmentPlan;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repository
{
    public class TreatmentPlanRepository : ITreatmentPlanRepository
    {
        private readonly string _connectionString;

        public TreatmentPlanRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<int> CreateTreatmentPlanAsync(CreateTreatmentPlanDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            INSERT INTO treatment_plans
            (
                doctor_id,
                title,
                description,
                phases_json,
                goals_json,
                faq_json,
                specialists_json,
                cover_image,
                price,
                old_price,
                phases_count,
                sessions_count,
                meditation_count,
                status,
                created_at
            )
            VALUES
            (
                @DoctorId,
                @Title,
                @Description,
                @PhasesJson,
                @GoalsJson,
                @FaqJson,
                @SpecialistsJson,
                @CoverImage,
                @Price,
                @OldPrice,
                @PhasesCount,
                @SessionsCount,
                @MeditationCount,
                @Status,
                GETDATE()
            );
            SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            return await conn.ExecuteScalarAsync<int>(sql, dto);
        }

        public async Task<IEnumerable<TreatmentPlanResponseDTO>> GetAllTreatmentPlansAsync()
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT
                plan_id        AS PlanId,
                title          AS Title,
                cover_image    AS CoverImage,
                price          AS Price,
                old_price      AS OldPrice,
                phases_count   AS PhasesCount,
                sessions_count AS SessionsCount,
                meditation_count AS MeditationCount,
                status         AS Status
            FROM treatment_plans
            ORDER BY created_at DESC
            ";

            return await conn.QueryAsync<TreatmentPlanResponseDTO>(sql);
        }

        public async Task<TreatmentPlanDetailsDTO?> GetTreatmentPlanByIdAsync(int planId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT
                plan_id          AS PlanId,
                doctor_id        AS DoctorId,
                title            AS Title,
                description      AS Description,
                phases_json      AS PhasesJson,
                goals_json       AS GoalsJson,
                faq_json         AS FaqJson,
                specialists_json AS SpecialistsJson,
                cover_image      AS CoverImage,
                price            AS Price,
                old_price        AS OldPrice,
                phases_count     AS PhasesCount,
                sessions_count   AS SessionsCount,
                meditation_count AS MeditationCount,
                status           AS Status,
                created_at       AS CreatedAt
            FROM treatment_plans
            WHERE plan_id = @PlanId
            ";

            return await conn.QueryFirstOrDefaultAsync<TreatmentPlanDetailsDTO>(
                sql,
                new { PlanId = planId }
            );
        }

        public async Task<int> SubscribeToPlanAsync(SubscribeTreatmentPlanDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            INSERT INTO treatment_plan_subscriptions
            (
                plan_id,
                patient_id,
                subscribed_at,
                status
            )
            VALUES
            (
                @PlanId,
                @PatientId,
                GETDATE(),
                1
            );
            SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            return await conn.ExecuteScalarAsync<int>(sql, dto);
        }

        public async Task<IEnumerable<TreatmentPlanSubscriptionResponseDTO>> GetPatientSubscriptionsAsync(int patientId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT
                subscription_id AS SubscriptionId,
                plan_id         AS PlanId,
                patient_id      AS PatientId,
                subscribed_at   AS SubscribedAt,
                status          AS Status
            FROM treatment_plan_subscriptions
            WHERE patient_id = @PatientId
            ORDER BY subscribed_at DESC
            ";

            return await conn.QueryAsync<TreatmentPlanSubscriptionResponseDTO>(
                sql,
                new { PatientId = patientId }
            );
        }
    }
}