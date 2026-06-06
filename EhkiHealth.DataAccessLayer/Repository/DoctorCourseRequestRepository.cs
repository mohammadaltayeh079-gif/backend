using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest;
using EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class DoctorCourseRequestRepository : IDoctorCourseRequestRepository
    {
        private readonly string _connectionString;
        private readonly IDoctorSubmissionRequestRepository _submissionRepository;

        public DoctorCourseRequestRepository(
            IConfiguration configuration,
            IDoctorSubmissionRequestRepository submissionRepository)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection is missing.");

            _submissionRepository = submissionRepository;
        }

        public async Task<int> CreateCourseRequestAsync(CreateDoctorCourseRequestDTO dto)
        {
            int requestId =
                await _submissionRepository.CreateSubmissionRequestAsync(
                    new CreateDoctorSubmissionRequestDTO
                    {
                        DoctorId = dto.DoctorId,
                        RequestType = "course"
                    });

            using SqlConnection connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            SqlTransaction transaction =
                (SqlTransaction)await connection.BeginTransactionAsync();

            try
            {
                string courseQuery = @"
                    INSERT INTO doctor_course_requests
                    (
                        request_id,
                        title,
                        description,
                        image_path,
                        goals_text,
                        price,
                        created_at
                    )
                    VALUES
                    (
                        @RequestId,
                        @Title,
                        @Description,
                        @ImagePath,
                        @GoalsText,
                        @Price,
                        GETDATE()
                    );

                    SELECT SCOPE_IDENTITY();
                ";

                using SqlCommand courseCommand =
                    new SqlCommand(courseQuery, connection, transaction);

                courseCommand.Parameters.AddWithValue("@RequestId", requestId);
                courseCommand.Parameters.AddWithValue("@Title", dto.Title);
                courseCommand.Parameters.AddWithValue("@Description", (object?)dto.Description ?? DBNull.Value);
                courseCommand.Parameters.AddWithValue("@ImagePath", (object?)dto.ImagePath ?? DBNull.Value);
                courseCommand.Parameters.AddWithValue("@GoalsText", (object?)dto.GoalsText ?? DBNull.Value);
                courseCommand.Parameters.AddWithValue("@Price", (object?)dto.Price ?? DBNull.Value);

                object? courseResult = await courseCommand.ExecuteScalarAsync();
                int courseRequestId = Convert.ToInt32(courseResult);

                foreach (var stage in dto.Stages)
                {
                    string stageQuery = @"
    INSERT INTO doctor_course_request_stages
    (
        course_request_id,
        stage_number,
        stage_title,
        stage_description,
        stage_benefit,
        videos_count
    )
    VALUES
    (
        @CourseRequestId,
        @StageNumber,
        @StageTitle,
        @StageDescription,
        @StageBenefit,
        @VideosCount
    );

    SELECT SCOPE_IDENTITY();
";

                    using SqlCommand stageCommand =
                        new SqlCommand(stageQuery, connection, transaction);

                    stageCommand.Parameters.AddWithValue("@CourseRequestId", courseRequestId);
                    stageCommand.Parameters.AddWithValue("@StageNumber", stage.StageNumber);
                    stageCommand.Parameters.AddWithValue("@StageTitle", stage.StageTitle);
                    stageCommand.Parameters.AddWithValue("@StageDescription",(object?)stage.StageDescription ?? DBNull.Value);
                    stageCommand.Parameters.AddWithValue("@StageBenefit", (object?)stage.StageBenefit ?? DBNull.Value);
                    stageCommand.Parameters.AddWithValue("@VideosCount", stage.VideosCount);

                    object? stageResult = await stageCommand.ExecuteScalarAsync();
                    int stageId = Convert.ToInt32(stageResult);

                    foreach (var video in stage.Videos)
                    {
                        string videoQuery = @"
                            INSERT INTO doctor_course_request_videos
                            (
                                stage_id,
                                video_number,
                                video_title,
                                video_description,
                                video_plan
                            )
                            VALUES
                            (
                                @StageId,
                                @VideoNumber,
                                @VideoTitle,
                                @VideoDescription,
                                @VideoPlan
                            )
                        ";

                        using SqlCommand videoCommand =
                            new SqlCommand(videoQuery, connection, transaction);

                        videoCommand.Parameters.AddWithValue("@StageId", stageId);
                        videoCommand.Parameters.AddWithValue("@VideoNumber", video.VideoNumber);
                        videoCommand.Parameters.AddWithValue("@VideoTitle", video.VideoTitle);
                        videoCommand.Parameters.AddWithValue("@VideoDescription", (object?)video.VideoDescription ?? DBNull.Value);
                        videoCommand.Parameters.AddWithValue("@VideoPlan", (object?)video.VideoPlan ?? DBNull.Value);

                        await videoCommand.ExecuteNonQueryAsync();
                    }
                }

                await transaction.CommitAsync();
                return courseRequestId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<DoctorCourseRequestDTO?> GetByIdAsync(int courseRequestId)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    cr.course_request_id,
                    cr.request_id,
                    cr.title,
                    cr.description,
                    cr.image_path,
                    cr.goals_text,
                    cr.price,
                    cr.created_at,
                    sr.status
                FROM doctor_course_requests cr
                INNER JOIN doctor_submission_requests sr
                    ON cr.request_id = sr.request_id
                WHERE cr.course_request_id = @CourseRequestId
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CourseRequestId", courseRequestId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            var course = MapCourse(reader);

            await reader.CloseAsync();

            course.Stages = await GetStagesByCourseRequestIdAsync(courseRequestId);

            return course;
        }

        public async Task<List<DoctorCourseRequestDTO>> GetAllAsync()
        {
            List<DoctorCourseRequestDTO> courses = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    cr.course_request_id,
                    cr.request_id,
                    cr.title,
                    cr.description,
                    cr.image_path,
                    cr.goals_text,
                    cr.price,
                    cr.created_at,
                    sr.status
                FROM doctor_course_requests cr
                INNER JOIN doctor_submission_requests sr
                    ON cr.request_id = sr.request_id
                ORDER BY cr.created_at DESC
            ";

            using SqlCommand command = new SqlCommand(query, connection);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                courses.Add(MapCourse(reader));
            }

            await reader.CloseAsync();

            foreach (var course in courses)
            {
                course.Stages = await GetStagesByCourseRequestIdAsync(course.CourseRequestId);
            }

            return courses;
        }

        public async Task<List<DoctorCourseRequestDTO>> GetByDoctorIdAsync(int doctorId)
        {
            List<DoctorCourseRequestDTO> courses = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    cr.course_request_id,
                    cr.request_id,
                    cr.title,
                    cr.description,
                    cr.image_path,
                    cr.goals_text,
                    cr.price,
                    cr.created_at,
                    sr.status
                FROM doctor_course_requests cr
                INNER JOIN doctor_submission_requests sr
                    ON cr.request_id = sr.request_id
                WHERE sr.doctor_id = @DoctorId
                ORDER BY cr.created_at DESC
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                courses.Add(MapCourse(reader));
            }

            await reader.CloseAsync();

            foreach (var course in courses)
            {
                course.Stages = await GetStagesByCourseRequestIdAsync(course.CourseRequestId);
            }

            return courses;
        }

        private DoctorCourseRequestDTO MapCourse(SqlDataReader reader)
        {
            return new DoctorCourseRequestDTO
            {
                CourseRequestId = Convert.ToInt32(reader["course_request_id"]),
                RequestId = Convert.ToInt32(reader["request_id"]),
                Title = reader["title"].ToString() ?? "",
                Description = reader["description"] == DBNull.Value ? null : reader["description"].ToString(),
                ImagePath = reader["image_path"] == DBNull.Value ? null : reader["image_path"].ToString(),
                GoalsText = reader["goals_text"] == DBNull.Value ? null : reader["goals_text"].ToString(),
                Price = reader["price"] == DBNull.Value ? null : Convert.ToDecimal(reader["price"]),
                CreatedAt = Convert.ToDateTime(reader["created_at"]),
                Status = reader["status"].ToString() ?? "",
                Stages = new List<DoctorCourseStageDTO>()
            };
        }

        private async Task<List<DoctorCourseStageDTO>> GetStagesByCourseRequestIdAsync(int courseRequestId)
        {
            List<DoctorCourseStageDTO> stages = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    stage_id,
                    stage_number,
                    stage_title,
                    stage_description,
                    stage_benefit,
                    videos_count
                FROM doctor_course_request_stages
                WHERE course_request_id = @CourseRequestId
                ORDER BY stage_number
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CourseRequestId", courseRequestId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                stages.Add(new DoctorCourseStageDTO
                {
                    StageId = Convert.ToInt32(reader["stage_id"]),
                    StageNumber = Convert.ToInt32(reader["stage_number"]),
                    StageTitle = reader["stage_title"].ToString() ?? "",
                    StageDescription = reader["stage_description"] == DBNull.Value? null: reader["stage_description"].ToString(),
                    StageBenefit = reader["stage_benefit"] == DBNull.Value ? null : reader["stage_benefit"].ToString(),
                    VideosCount = Convert.ToInt32(reader["videos_count"]),
                    Videos = new List<DoctorCourseVideoDTO>()
                });
            }

            await reader.CloseAsync();

            foreach (var stage in stages)
            {
                stage.Videos = await GetVideosByStageIdAsync(stage.StageId);
            }

            return stages;
        }

        private async Task<List<DoctorCourseVideoDTO>> GetVideosByStageIdAsync(int stageId)
        {
            List<DoctorCourseVideoDTO> videos = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT 
                    planned_video_id,
                    video_number,
                    video_title,
                    video_description,
                    video_plan
                FROM doctor_course_request_videos
                WHERE stage_id = @StageId
                ORDER BY video_number
            ";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@StageId", stageId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                videos.Add(new DoctorCourseVideoDTO
                {
                    PlannedVideoId = Convert.ToInt32(reader["planned_video_id"]),
                    VideoNumber = Convert.ToInt32(reader["video_number"]),
                    VideoTitle = reader["video_title"].ToString() ?? "",
                    VideoDescription = reader["video_description"] == DBNull.Value ? null : reader["video_description"].ToString(),
                    VideoPlan = reader["video_plan"] == DBNull.Value ? null : reader["video_plan"].ToString()
                });
            }

            return videos;
        }
        public async Task<bool> UpdateStatusAsync(
            int courseRequestId,
            string status)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
        UPDATE doctor_submission_requests
        SET status = @Status
        WHERE request_id =
        (
            SELECT request_id
            FROM doctor_course_requests
            WHERE course_request_id = @CourseRequestId
        )
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseRequestId", courseRequestId);
            command.Parameters.AddWithValue("@Status", status);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
        public async Task<int> GetPublishedCoursesCountAsync(int doctorId)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
        SELECT COUNT(*)
        FROM doctor_course_requests dcr
        INNER JOIN doctor_submission_requests dsr
            ON dcr.request_id = dsr.request_id
        WHERE dsr.doctor_id = @DoctorId
          AND dsr.status = 'published'
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }
        public async Task<bool> UpdateImageAsync(
    int courseRequestId,
    string imagePath)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            string query = @"
        UPDATE doctor_course_requests
        SET image_path = @ImagePath
        WHERE course_request_id = @CourseRequestId
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseRequestId", courseRequestId);
            command.Parameters.AddWithValue("@ImagePath", imagePath);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            return rows > 0;
        }
    }

}

   