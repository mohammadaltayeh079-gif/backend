namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class DoctorRegistrationRequestDetailsDTO
    {
        public int RequestId { get; set; }

        public int SpecialtyId { get; set; }

        public string Password { get; set; } = string.Empty;

        public string FullNameAr { get; set; } = string.Empty;

        public string FullNameEn { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string NationalId { get; set; } = string.Empty;

        public string SpecialtyName { get; set; } = string.Empty;

        public string Specialty { get; set; } = string.Empty;

        public string StudyPlace { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? ProfileImage { get; set; }

        public DateTime CreatedAt { get; set; }
        public int? YearsOfExperience { get; set; }
        public string Certificates { get; set; } = string.Empty;

        public List<DoctorRequestFileDTO> Files { get; set; } = new();
    }
}