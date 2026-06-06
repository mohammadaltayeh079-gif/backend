namespace EhkiHealth.BusinessLayer.DTO.Sessions
{
    public class JoinVoiceSessionDTO
    {
        public string SessionId { get; set; } = string.Empty;
        public int PatientId { get; set; }
    }
}