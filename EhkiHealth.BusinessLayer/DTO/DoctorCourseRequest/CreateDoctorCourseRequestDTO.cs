using Microsoft.AspNetCore.Http;

namespace EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest
{
    public class CreateDoctorCourseRequestDTO
    {
        public int DoctorId { get; set; }

        public string Title { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }

        public IFormFile? ImageFile { get; set; }

        public string? GoalsText { get; set; }

        public decimal? Price { get; set; }

        public List<CreateDoctorCourseStageDTO> Stages { get; set; } = new();
    }
}