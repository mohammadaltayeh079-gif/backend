using Microsoft.AspNetCore.Http;

namespace EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest
{
    public class UploadCourseImageDTO
    {
        public IFormFile Image { get; set; }
    }
}