namespace EhkiHealth.BusinessLayer.DTO.Exercise
{
    public class ExerciseVideoDTO
    {
        public string VideoUrl { get; set; }
        public string Thumbnail { get; set; }
        public int? DurationSeconds { get; set; }
        public int? OrderIndex { get; set; }
    }
}