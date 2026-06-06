using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Sessions
{
    public class CreateIndividualSessionDTO
    {
        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public int? Duration { get; set; } // بالدقائق
    }
}
