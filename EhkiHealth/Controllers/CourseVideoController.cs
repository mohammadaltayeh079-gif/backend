using Microsoft.AspNetCore.Mvc;
using EhkiHealth.BusinessLayer.DTO.CourseVideo;
using EhkiHealth.BusinessLayer.Services;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseVideoController : ControllerBase
    {
        private readonly CourseVideoService _service;

        public CourseVideoController(
            CourseVideoService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadVideo(
            [FromForm] UploadCourseVideoDTO dto)
        {
            try
            {
                if (dto.VideoFile == null || dto.VideoFile.Length == 0)
                {
                    return BadRequest(new
                    {
                        message = "Video file is required."
                    });
                }

                string uploadsFolder =
                    Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "uploads",
                        "course-videos"
                    );

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileName =
                    $"{Guid.NewGuid()}_{dto.VideoFile.FileName}";

                string filePath =
                    Path.Combine(uploadsFolder, fileName);

                using (FileStream stream =
                    new FileStream(filePath, FileMode.Create))
                {
                    await dto.VideoFile.CopyToAsync(stream);
                }

                string relativePath =
                    $"/uploads/course-videos/{fileName}";

                CourseVideoDTO videoDto =
                    new CourseVideoDTO
                    {
                        CourseRequestId = dto.CourseRequestId,
                        StageId = dto.StageId,
                        VideoTitle = dto.VideoTitle,
                        VideoDescription = dto.VideoDescription,
                        VideoPath = relativePath,
                        VideoOrder = dto.VideoOrder
                    };

                int id =
                    await _service.UploadVideoAsync(videoDto);

                return Ok(new
                {
                    message = "Video uploaded successfully.",
                    videoId = id,
                    path = relativePath
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("{courseRequestId}")]
        public async Task<IActionResult> GetCourseVideos(
            int courseRequestId)
        {
            var videos =
                await _service.GetByCourseRequestIdAsync(
                    courseRequestId
                );

            return Ok(videos);
        }
    }
}