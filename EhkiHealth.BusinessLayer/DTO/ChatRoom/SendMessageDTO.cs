namespace EhkiHealth.BusinessLayer.DTO.ChatRoom
{
    public class SendMessageDTO
    {
        public int RoomId { get; set; }
        public string SenderType { get; set; }
        public int SenderId { get; set; }
        public string MessageText { get; set; }
    }
}