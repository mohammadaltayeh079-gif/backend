using EhkiHealth.BusinessLayer.Enums;
using System.Data;

namespace EhkiHealth.BusinessLayer.DTO.Sessions
{
    public class SessionResponseDTO
    {
        public string SessionId { get; set; }
        public int DoctorId { get; set; }
        public int? PatientId { get; set; }
        public string SessionCode { get; set; }
        public string SessionType { get; set; }
        public SessionStatus Status { get; set; }
        public ConnectionStatus ConnectionStatus { get; set; }
        public bool IsUsed { get; set; }
        public int? Duration { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime? SessionDate { get; set; }
        public TimeSpan? SessionTime { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public string EndReason { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? DoctorName { get; set; }
        public string? Specialty { get; set; }
        public string? DoctorImage { get; set; }
    }
}