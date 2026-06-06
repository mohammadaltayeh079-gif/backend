using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class CreateDoctorDTO
    {

        //هذا يستخدم لما الادمن يوافق على طلب الدكتور
        //نحول الطلب إلى Doctor فعلي داخل جدول doctors
        public string FullNameAr { get; set; }
        public string FullNameEn { get; set; }

        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }

        public string Specialty { get; set; }
        public string? StudyPlace { get; set; }

        public int RequestId { get; set; }
    }
}

