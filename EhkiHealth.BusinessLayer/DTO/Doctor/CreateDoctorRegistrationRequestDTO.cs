using Microsoft.AspNetCore.Http;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class CreateDoctorRegistrationRequestDTO
    {
        public string Specialty { get; set; } = string.Empty;

        public string StudyPlace { get; set; } = string.Empty;

        public string FullNameAr { get; set; } = string.Empty;

        public string FullNameEn { get; set; } = string.Empty;

        public string NationalId { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }
        public string Certificates { get; set; } = string.Empty;

        public IFormFile? ProfileImage { get; set; }
    }
}