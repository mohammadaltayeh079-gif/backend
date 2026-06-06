namespace EhkiHealth.BusinessLayer.DTO.Course
{
    public class CreateCourseDTO
    {
        public int DoctorId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImage { get; set; }
        public decimal? Price { get; set; }
        public string GoalsJson { get; set; }
        public string SectionsJson { get; set; }
    }
}