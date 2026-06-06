using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class UpdateDoctorProfileDTO
    {
        public int DoctorId { get; set; }

        public string Bio { get; set; } = string.Empty;
        public int YearsOfExperience { get; set; }

        public decimal SessionPrice { get; set; }

        public string ProfileImageUrl { get; set; } = string.Empty;
    }
}
