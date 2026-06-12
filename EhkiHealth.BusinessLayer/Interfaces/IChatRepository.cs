using EhkiHealth.BusinessLayer.DTO.ChatRoom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IChatRepository
    {
        Task<int> CreateRoomAsync(CreateChatRoomDTO createChatRoomDTO);

        Task<int> SendMessageAsync(SendMessageDTO sendMessageDTO);

        Task<IEnumerable<ChatMessageResponseDTO>> GetMessagesAsync(int roomId);

        Task<IEnumerable<ChatRoomResponseDTO>> GetUserRoomsAsync(int userId, string userType);

        Task<int> MarkMessagesAsReadAsync(int roomId, int userId);
        Task<ChatRoomNotifyDTO?> GetRoomNotifyDetailsAsync(int roomId);
    }
}
