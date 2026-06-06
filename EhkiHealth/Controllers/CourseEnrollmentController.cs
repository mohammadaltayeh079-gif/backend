using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseEnrollmentController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CourseEnrollmentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );
        }

        [HttpGet("check")]
        public async Task<IActionResult> CheckEnrollment(int patientId, int courseId)
        {
            using var connection = CreateConnection();

            var exists = await connection.ExecuteScalarAsync<int>(
                @"
                SELECT COUNT(1)
                FROM course_enrollments
                WHERE patient_id = @PatientId
                  AND course_id = @CourseId
                ",
                new { PatientId = patientId, CourseId = courseId }
            );

            return Ok(new { isEnrolled = exists > 0 });
        }

        [HttpPost("enroll")]
        public async Task<IActionResult> Enroll([FromBody] EnrollCourseRequest request)
        {
            using var connection = CreateConnection();

            var exists = await connection.ExecuteScalarAsync<int>(
                @"
                SELECT COUNT(1)
                FROM course_enrollments
                WHERE patient_id = @PatientId
                  AND course_id = @CourseId
                ",
                new { request.PatientId, request.CourseId }
            );

            if (exists > 0)
                return Ok(new { message = "Already enrolled" });

            await connection.ExecuteAsync(
                @"
                INSERT INTO course_enrollments (course_id, patient_id, enrolled_at)
                VALUES (@CourseId, @PatientId, GETDATE())
                ",
                new { request.CourseId, request.PatientId }
            );

            return Ok(new { message = "Enrolled successfully" });
        }
        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetPatientCourses(int patientId)
        {
            using var connection = CreateConnection();
            var courses = await connection.QueryAsync(
                @"
    SELECT
        dcr.course_request_id AS CourseRequestId,
        dsr.doctor_id AS DoctorId,
        dcr.title AS Title,
        dcr.description AS Description,
        dcr.goals_text AS GoalsText,
        dcr.price AS Price,
        CASE
            WHEN dcr.image_path LIKE 'file:%' THEN NULL
            ELSE dcr.image_path
        END AS ImagePath,
        dsr.status AS Status,
        ce.enrolled_at AS EnrolledAt
    FROM course_enrollments ce
    INNER JOIN doctor_course_requests dcr
        ON ce.course_id = dcr.course_request_id
    INNER JOIN doctor_submission_requests dsr
        ON dcr.request_id = dsr.request_id
    WHERE ce.patient_id = @PatientId
    ORDER BY ce.enrolled_at DESC
    ",
                new { PatientId = patientId }
            );

            return Ok(courses);
        }


        [HttpGet("course/{courseId}/subscribers")]
        public async Task<IActionResult> GetCourseSubscribers(int courseId)
        {
            using var connection = CreateConnection();

            var subscribers = await connection.QueryAsync(
                @"
        SELECT
            ce.enrollment_id AS EnrollmentId,
            ce.course_id AS CourseId,
            ce.patient_id AS PatientId,
            ce.enrolled_at AS EnrolledAt,

            p.nickname AS PatientName,
            p.avatar AS Avatar,

            dcr.title AS CourseTitle,
            dcr.price AS CoursePrice
        FROM course_enrollments ce
        INNER JOIN patients p
            ON ce.patient_id = p.patient_id
        INNER JOIN doctor_course_requests dcr
            ON ce.course_id = dcr.course_request_id
        WHERE ce.course_id = @CourseId
        ORDER BY ce.enrolled_at DESC
        ",
                new { CourseId = courseId }
            );

            return Ok(subscribers);
        }
    }

    public class EnrollCourseRequest
    {
        public int PatientId { get; set; }
        public int CourseId { get; set; }
    }


}