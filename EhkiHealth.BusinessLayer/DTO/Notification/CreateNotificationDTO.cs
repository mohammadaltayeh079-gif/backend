using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Notification
{
    public class CreateNotificationDTO
    {
        //يُستخدم لما بدك تنشئ إشعار جديد
        public string UserId { get; set; } = string.Empty;      // المريض أو الدكتور
        public string UserType { get; set; } = string.Empty;    // "Patient" أو "Doctor"
        public string NotificationType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

    }
}