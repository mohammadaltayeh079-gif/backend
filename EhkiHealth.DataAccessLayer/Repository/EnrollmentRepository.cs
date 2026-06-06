using Dapper;
using EhkiHealth.BusinessLayer.DTO.Course;
using EhkiHealth.BusinessLayer.DTO.Enrollment;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EhkiHealth.DataAccessLayer.Repository
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly string _connectionString;

        public EnrollmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        // 🔹 تسجيل المستخدم في كورس
        public async Task<int> EnrollAsync(EnrollCourseDTO enrollCourseDTO)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            INSERT INTO course_enrollments (course_id, patient_id, enrolled_at)
            VALUES (@CourseId, @PatientId, GETDATE());

            SELECT CAST(SCOPE_IDENTITY() as int);
            ";

            var enrollmentId = await conn.ExecuteScalarAsync<int>(sql, enrollCourseDTO);
            return enrollmentId;
        }

        // 🔹 التحقق إذا المستخدم مشترك
        public async Task<bool> IsUserEnrolledAsync(int courseId, int patientId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT COUNT(1)
            FROM course_enrollments
            WHERE course_id = @CourseId AND patient_id = @PatientId
            ";

            var count = await conn.ExecuteScalarAsync<int>(sql, new
            {
                CourseId = courseId,
                PatientId = patientId
            });

            return count > 0;
        }

        // 🔹 جلب كورسات المستخدم
        public async Task<IEnumerable<CourseResponseDTO>> GetUserCoursesAsync(int patientId)
        {
            using var conn = new SqlConnection(_connectionString);

            var sql = @"
            SELECT 
                c.course_id AS CourseId,
                c.title AS Title,
                c.price AS Price,
                c.videos_count AS VideosCount
            FROM courses c
            INNER JOIN course_enrollments e 
                ON c.course_id = e.course_id
            WHERE e.patient_id = @PatientId
            ";

            var result = await conn.QueryAsync<CourseResponseDTO>(
                sql,
                new { PatientId = patientId }
            );

            return result;
        }
    }
}