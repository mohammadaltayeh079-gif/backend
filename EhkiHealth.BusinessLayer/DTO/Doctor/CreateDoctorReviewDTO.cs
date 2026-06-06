using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class CreateDoctorReviewDTO
    {
        public int DoctorId { get; set; }//يربط التقييم بالدكتور
        public int PatientId { get; set; }//يربط التقييم بالمريض

        public int Rating { get; set; } // من 1 إلى 5

        public string Comment { get; set; } = string.Empty;
    }
}
