using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class DoctorPatientDTO
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = "";
        public string Avatar { get; set; } = "";
        public string ConnectionType { get; set; } = "";
        public string ItemTitle { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}
