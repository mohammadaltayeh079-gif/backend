namespace EhkiHealth.BusinessLayer.DTO.Exercise
{
    public class CreateExerciseDTO
    {
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }
        public string Tip { get; set; }
        public string Image { get; set; }
        public string ExerciseType { get; set; }
        public string NavigationType { get; set; }
        public string VideosJson { get; set; }
        public string InteractionJson { get; set; }
    }
}