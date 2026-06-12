using EhkiHealth.BusinessLayer.DTO.ChatRoom;
using EhkiHealth.BusinessLayer.Interfaces;
using EhkiHealth.BusinessLayer.DTO.Notification;
namespace EhkiHealth.BusinessLayer.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _chatRepository;
        private readonly NotificationService _notificationService;

        public ChatService(
            IChatRepository chatRepository,
            NotificationService notificationService)
        {
            _chatRepository = chatRepository;
            _notificationService = notificationService;
        }


        public async Task<int> CreateRoomAsync(CreateChatRoomDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.DoctorId <= 0)
                throw new ArgumentException("Invalid creator id");

            if (dto.PatientId <= 0)
                throw new ArgumentException("Invalid receiver id");

            return await _chatRepository.CreateRoomAsync(dto);
        }


        public async Task<int> SendMessageAsync(SendMessageDTO dto)
        {
            if (dto.RoomId <= 0)
                throw new ArgumentException("Invalid room id");

            if (dto.SenderId <= 0)
                throw new ArgumentException("Invalid sender id");

            if (string.IsNullOrWhiteSpace(dto.MessageText))
                throw new ArgumentException("Message cannot be empty");

            var messageId = await _chatRepository.SendMessageAsync(dto);

            var room = await _chatRepository.GetRoomNotifyDetailsAsync(dto.RoomId);

            if (room != null)
            {
                if (dto.SenderType == "Patient")
                {
                    await _notificationService.CreateNotificationAsync(new CreateNotificationDTO
                    {
                        UserId = room.DoctorId.ToString(),
                        UserType = "Doctor",
                        Title = "رسالة جديدة",
                        Message = $"لديك رسالة جديدة من {room.PatientName}",
                        NotificationType = "chat_reply"
                    });
                }
                else if (dto.SenderType == "Doctor")
                {
                    await _notificationService.CreateNotificationAsync(new CreateNotificationDTO
                    {
                        UserId = room.PatientId.ToString(),
                        UserType = "Patient",
                        Title = "رسالة جديدة",
                        Message = $"لديك رسالة جديدة من الدكتور {room.DoctorName}",
                        NotificationType = "chat_reply"
                    });
                }
            }

            return messageId;
        }


        public async Task<IEnumerable<ChatMessageResponseDTO>> GetMessagesAsync(int roomId)
        {
            if (roomId <= 0)
                throw new ArgumentException("Invalid room id");

            return await _chatRepository.GetMessagesAsync(roomId);
        }

 
        public async Task<IEnumerable<ChatRoomResponseDTO>> GetUserRoomsAsync(int userId, string userType)
        {
            if (userId <= 0)
                throw new ArgumentException("Invalid user id");

            if (string.IsNullOrWhiteSpace(userType))
                throw new ArgumentException("User type is required");

            return await _chatRepository.GetUserRoomsAsync(userId, userType);
        }

 
        public async Task<int> MarkMessagesAsReadAsync(int roomId, int userId)
        {
            if (roomId <= 0 || userId <= 0)
                throw new ArgumentException("Invalid room or user id");

            return await _chatRepository.MarkMessagesAsReadAsync(roomId, userId);
        }
    }
}