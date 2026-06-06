using Dapper;
using EhkiHealth.BusinessLayer.DTO.Exercise;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace EhkiHealth.DataAccessLayer.Repository
{
    public class ExerciseRepository : IExerciseRepository
    {
        private readonly string _connectionString;

        public ExerciseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<int> CreateExerciseAsync(CreateExerciseDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            INSERT INTO exercises 
            (
                title,
                short_description,
                description,
                tip,
                image,
                exercise_type,
                navigation_type,
                videos_json,
                interaction_json,
                created_at
            )
            VALUES 
            (
                @Title,
                @ShortDescription,
                @Description,
                @Tip,
                @Image,
                @ExerciseType,
                @NavigationType,
                @VideosJson,
                @InteractionJson,
                GETDATE()
            );
            SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            return await conn.ExecuteScalarAsync<int>(sql, dto);
        }

        public async Task<IEnumerable<ExerciseResponseDTO>> GetAllExercisesAsync()
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT 
                id              AS ExerciseId,
                title           AS Title,
                short_description AS ShortDescription,
                image           AS Image,
                exercise_type   AS ExerciseType
            FROM exercises
            ORDER BY created_at DESC
            ";

            return await conn.QueryAsync<ExerciseResponseDTO>(sql);
        }

        public async Task<ExerciseDetailsDTO?> GetExerciseByIdAsync(int exerciseId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT 
                id                AS ExerciseId,
                title             AS Title,
                short_description AS ShortDescription,
                description       AS Description,
                tip               AS Tip,
                image             AS Image,
                exercise_type     AS ExerciseType,
                navigation_type   AS NavigationType,
                videos_json       AS VideosJson,
                interaction_json  AS InteractionJson,
                created_at        AS CreatedAt,
                updated_at        AS UpdatedAt
            FROM exercises
            WHERE id = @ExerciseId
            ";

            var row = await conn.QueryFirstOrDefaultAsync<dynamic>(
                sql,
                new { ExerciseId = exerciseId }
            );

            if (row == null) return null;

            var exercise = new ExerciseDetailsDTO
            {
                ExerciseId = row.ExerciseId,
                Title = row.Title,
                ShortDescription = row.ShortDescription,
                Description = row.Description,
                Tip = row.Tip,
                Image = row.Image,
                ExerciseType = row.ExerciseType,
                NavigationType = row.NavigationType,
                InteractionJson = row.InteractionJson,
                CreatedAt = row.CreatedAt,
                UpdatedAt = row.UpdatedAt,
                Videos = string.IsNullOrEmpty(row.VideosJson)
                    ? new List<ExerciseVideoDTO>()
                    : JsonSerializer.Deserialize<List<ExerciseVideoDTO>>(row.VideosJson)
            };

            return exercise;
        }
    }
}