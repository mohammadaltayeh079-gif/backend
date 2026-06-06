namespace EhkiHealth.BusinessLayer.DTO.CourseVideo
{
    public class CourseVideoDTO
    {
        public int VideoId { get; set; }
        public int CourseRequestId { get; set; }
        public int StageId { get; set; }
        public string VideoTitle { get; set; }
        public string? VideoDescription { get; set; }
        public string VideoPath { get; set; }
        public int VideoOrder { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}