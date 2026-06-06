using EhkiHealth.BusinessLayer.DTO.ChatRoom;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IChatService
    {
        Task<int> CreateRoomAsync(
            CreateChatRoomDTO createChatRoomDTO);

        Task<int> SendMessageAsync(
            SendMessageDTO sendMessageDTO);

        Task<IEnumerable<ChatMessageResponseDTO>>
            GetMessagesAsync(int roomId);

        Task<IEnumerable<ChatRoomResponseDTO>>
            GetUserRoomsAsync(
                int userId,
                string userType);

        Task<int> MarkMessagesAsReadAsync(
            int roomId,
            int userId);
    }
}