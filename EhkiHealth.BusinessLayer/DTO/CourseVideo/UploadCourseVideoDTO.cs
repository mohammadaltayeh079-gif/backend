using Microsoft.AspNetCore.Http;

namespace EhkiHealth.BusinessLayer.DTO.CourseVideo
{
    public class UploadCourseVideoDTO
    {
        public int CourseRequestId { get; set; }
        public int StageId { get; set; }
        public string VideoTitle { get; set; }
        public string? VideoDescription { get; set; }
        public int VideoOrder { get; set; }
        public IFormFile VideoFile { get; set; }
    }
}