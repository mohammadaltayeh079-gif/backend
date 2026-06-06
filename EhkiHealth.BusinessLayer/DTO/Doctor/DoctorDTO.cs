using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class DoctorDTO
    {
        public int DoctorId { get; set; }

        public string Specialty { get; set; }

        public string FullNameAr { get; set; } = string.Empty;
        public string FullNameEn { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? ProfileImage { get; set; }
        public bool IsActive { get; set; }
        public string? IntroVideoPath { get; set; }
        public int YearsOfExperience { get; set; }
        public string Certificates { get; set; } = string.Empty;
    }
}