using Dapper;
using EhkiHealth.BusinessLayer.DTO.Course;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace EhkiHealth.DataAccessLayer.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly string _connectionString;

        public CourseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<int> CreateCourseAsync(CreateCourseDTO dto)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            INSERT INTO courses 
            (
                doctor_id,
                title,
                description,
                cover_image,
                price,
                goals_json,
                sections_json,
                created_at
            )
            VALUES 
            (
                @DoctorId,
                @Title,
                @Description,
                @CoverImage,
                @Price,
                @GoalsJson,
                @SectionsJson,
                GETDATE()
            );
            SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            return await conn.ExecuteScalarAsync<int>(sql, dto);
        }

        public async Task<IEnumerable<CourseResponseDTO>> GetAllCoursesAsync()
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
    SELECT 
        course_id    AS CourseId,
        title        AS Title,
        price        AS Price,
        videos_count AS VideosCount,
        cover_image  AS CoverImage
    FROM courses
    ORDER BY created_at DESC
    ";

            return await conn.QueryAsync<CourseResponseDTO>(sql);
        }
        public async Task<CourseDetailsDTO?> GetCourseByIdAsync(int courseId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT 
                course_id     AS CourseId,
                title         AS Title,
                description   AS Description,
                cover_image   AS CoverImage,
                price         AS Price,
                videos_count  AS VideosCount,
                sections_json AS SectionsJson,
                goals_json    AS GoalsJson
            FROM courses
            WHERE course_id = @CourseId
            ";

            var row = await conn.QueryFirstOrDefaultAsync<dynamic>(
                sql,
                new { CourseId = courseId }
            );

            if (row == null) return null;

            return new CourseDetailsDTO
            {
                CourseId = row.CourseId,
                Title = row.Title,
                Description = row.Description,
                CoverImage = row.CoverImage,
                Price = row.Price,
                VideosCount = row.VideosCount,
                Sections = string.IsNullOrEmpty(row.SectionsJson)
                    ? new List<CourseSectionDTO>()
                    : JsonSerializer.Deserialize<List<CourseSectionDTO>>(row.SectionsJson),
                Goals = string.IsNullOrEmpty(row.GoalsJson)
                    ? new List<CourseGoalDTO>()
                    : JsonSerializer.Deserialize<List<CourseGoalDTO>>(row.GoalsJson)
            };
        }

        public async Task<int> UpdateVideosCountAsync(int courseId, int videosCount)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            UPDATE courses
            SET videos_count = @VideosCount
            WHERE course_id = @CourseId
            ";

            return await conn.ExecuteAsync(sql, new
            {
                CourseId = courseId,
                VideosCount = videosCount
            });
        }
    }
}