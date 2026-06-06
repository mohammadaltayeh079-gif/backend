using EhkiHealth.BusinessLayer.DTO.Exercise;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IExerciseService
    {
        Task<int> CreateExerciseAsync(
            CreateExerciseDTO createExerciseDTO);

        Task<IEnumerable<ExerciseResponseDTO>>
            GetAllExercisesAsync();

        Task<ExerciseDetailsDTO?>
            GetExerciseByIdAsync(int exerciseId);


    }
}