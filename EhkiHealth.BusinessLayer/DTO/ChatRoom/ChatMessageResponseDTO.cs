using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.DTO.ChatRoom
{
    public class ChatMessageResponseDTO
    {
        public int MessageId { get; set; }
        public string SenderType { get; set; }
        public int SenderId { get; set; }
        public string MessageText { get; set; }
        public DateTime? SentAt { get; set; }
        public bool IsRead { get; set; }
    }
}