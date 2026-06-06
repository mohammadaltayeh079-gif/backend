using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.ChatRoom
{
    public class CreateChatRoomDTO
    {
        public int PatientId { get; set; }

        public int DoctorId { get; set; }
    }
}
