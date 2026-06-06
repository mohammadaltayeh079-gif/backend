using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class UpdateDoctorDTO
    {
        public int DoctorId { get; set; }

        public string FullNameAr { get; set; } = string.Empty;
        public string FullNameEn { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty; 

        public bool IsActive { get; set; }
    }
}
