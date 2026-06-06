using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.ChatRoom
{
    public class ChatRoomResponseDTO
    {
        public int RoomId { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public string? PatientName { get; set; }

        public string? DoctorName { get; set; }

        public string? Specialty { get; set; }

        public string Status { get; set; }

        public DateTime? LastMessageAt { get; set; }
    }
}
