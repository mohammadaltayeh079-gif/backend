using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class DoctorListDTO
    {
        public int DoctorId { get; set; }

        public string FullNameAr { get; set; } = string.Empty;

        public string SpecialtyName { get; set; } = string.Empty;

        public bool IsActive { get; set; }
        public string? ProfileImage { get; set; }
    }
}
