namespace EhkiHealth.BusinessLayer.DTO.Patient
{
    public class CreatePatientDTO
    {
        public Guid AppUuid { get; set; }
        public string Nickname { get; set; }
        public string Avatar { get; set; }
    }
}