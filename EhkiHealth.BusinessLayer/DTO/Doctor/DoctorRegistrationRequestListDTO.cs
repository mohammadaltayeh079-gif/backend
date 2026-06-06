using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Doctor
{
    public class DoctorRegistrationRequestListDTO
    {
        public int RequestId { get; set; }//رقم الطلب

        public string FullNameAr { get; set; } = string.Empty;
        public string FullNameEn { get; set; } = string.Empty;

        public string Email { get; set; }

        public string SpecialtyName { get; set; }//اسم التخصص مش id
        //عشان يعرض اسم التخصص مش رقمه

        public string Status { get; set; }
        /*
            Pending
            approved
            rejected
         */
        public DateTime CreatedAt { get; set; }//تاريخ تقديم الطلب
    }
}
