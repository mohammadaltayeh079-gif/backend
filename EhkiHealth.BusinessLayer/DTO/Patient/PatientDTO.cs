namespace EhkiHealth.BusinessLayer.DTO.Patient
{
    public class PatientDTO
    {
        public int PatientId { get; set; }
        public Guid AppUuid { get; set; }
        public string Nickname { get; set; }
        public string Avatar { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastActiveAt { get; set; }
    }
}