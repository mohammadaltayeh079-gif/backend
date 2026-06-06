using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.Notification
{
    public class NotificationDTO
    {
        //يُستخدم لعرض الإشعارات للمستخدم
        public int NotificationId { get; set; }

        public string UserId { get; set; } = string.Empty;
        public string UserType { get; set; } = string.Empty;
        public string NotificationType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }


        public DateTime CreatedAt { get; set; }
    }
}