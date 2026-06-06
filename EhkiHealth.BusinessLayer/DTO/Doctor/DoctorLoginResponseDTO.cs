using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class DoctorLoginResponseDTO
    {
        public int DoctorId { get; set; }
        public string FullNameAr { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Specialty { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
