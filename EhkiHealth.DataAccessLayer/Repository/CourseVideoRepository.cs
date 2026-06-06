using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using EhkiHealth.BusinessLayer.DTO.CourseVideo;
using EhkiHealth.DataAccessLayer.Interfaces;

namespace EhkiHealth.DataAccessLayer.Repositories
{
    public class CourseVideoRepository : ICourseVideoRepository
    {
        private readonly string _connectionString;

        public CourseVideoRepository(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new Exception("DefaultConnection not found");
        }

        public async Task<int> UploadVideoAsync(CourseVideoDTO dto)
        {
            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                INSERT INTO course_videos
                (
                    course_request_id,
                    stage_id,
                    video_title,
                    video_description,
                    video_path,
                    video_order
                )
                VALUES
                (
                    @CourseRequestId,
                    @StageId,
                    @VideoTitle,
                    @VideoDescription,
                    @VideoPath,
                    @VideoOrder
                );

                SELECT SCOPE_IDENTITY();
            ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseRequestId", dto.CourseRequestId);
            command.Parameters.AddWithValue("@StageId", dto.StageId);
            command.Parameters.AddWithValue("@VideoTitle", dto.VideoTitle);
            command.Parameters.AddWithValue("@VideoDescription", (object?)dto.VideoDescription ?? DBNull.Value);
            command.Parameters.AddWithValue("@VideoPath", dto.VideoPath);
            command.Parameters.AddWithValue("@VideoOrder", dto.VideoOrder);

            await connection.OpenAsync();

            object? result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }

        public async Task<List<CourseVideoDTO>> GetByCourseRequestIdAsync(int courseRequestId)
        {
            List<CourseVideoDTO> videos = new();

            using SqlConnection connection = new SqlConnection(_connectionString);

            string query = @"
                SELECT *
                FROM course_videos
                WHERE course_request_id = @CourseRequestId
                ORDER BY video_order
            ";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CourseRequestId", courseRequestId);

            await connection.OpenAsync();

            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                videos.Add(new CourseVideoDTO
                {
                    VideoId = Convert.ToInt32(reader["video_id"]),
                    CourseRequestId = Convert.ToInt32(reader["course_request_id"]),
                    StageId = Convert.ToInt32(reader["stage_id"]),
                    VideoTitle = reader["video_title"].ToString() ?? "",
                    VideoDescription =
                        reader["video_description"] == DBNull.Value
                            ? null
                            : reader["video_description"].ToString(),
                    VideoPath = reader["video_path"].ToString() ?? "",
                    VideoOrder = Convert.ToInt32(reader["video_order"]),
                    UploadedAt = Convert.ToDateTime(reader["uploaded_at"])
                });
            }

            return videos;
        }
    }
}