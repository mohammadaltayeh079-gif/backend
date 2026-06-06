namespace EhkiHealth.BusinessLayer.DTO.Exercise
{
    public class ExerciseDetailsDTO
    {
        public int ExerciseId { get; set; }
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }
        public string Tip { get; set; }
        public string Image { get; set; }
        public string ExerciseType { get; set; }
        public string NavigationType { get; set; }
        public List<ExerciseVideoDTO> Videos { get; set; }
        public string InteractionJson { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}