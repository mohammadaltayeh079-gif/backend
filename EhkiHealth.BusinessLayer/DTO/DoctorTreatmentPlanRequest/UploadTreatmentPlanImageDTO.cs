using Microsoft.AspNetCore.Http;

namespace EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest
{
    public class UploadTreatmentPlanImageDTO
    {
        public IFormFile Image { get; set; }
    }
}