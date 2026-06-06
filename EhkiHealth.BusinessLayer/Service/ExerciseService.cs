using EhkiHealth.BusinessLayer.DTO.Exercise;
using EhkiHealth.BusinessLayer.Interfaces;

namespace EhkiHealth.BusinessLayer.Services
{
    public class ExerciseService : IExerciseService
    {
        private readonly IExerciseRepository _exerciseRepository;

        public ExerciseService(IExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

   
        public async Task<int> CreateExerciseAsync(CreateExerciseDTO dto)
        {
            ValidateCreateExercise(dto);

            return await _exerciseRepository.CreateExerciseAsync(dto);
        }

 
        public Task<IEnumerable<ExerciseResponseDTO>> GetAllExercisesAsync()
            => _exerciseRepository.GetAllExercisesAsync();

    
        public async Task<ExerciseDetailsDTO?> GetExerciseByIdAsync(int exerciseId)
        {
            ValidateExerciseId(exerciseId);

            return await _exerciseRepository.GetExerciseByIdAsync(exerciseId);
        }
       

        private void ValidateCreateExercise(CreateExerciseDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Title is required");

            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new ArgumentException("Description is required");

            if (string.IsNullOrWhiteSpace(dto.ShortDescription))
                throw new ArgumentException("Short description is required");

            //if (dto.ExerciseType == 0)
            //    throw new ArgumentException("Invalid Exercise Type");
        }

        private void ValidateExerciseId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid Exercise Id");
        }
    }
}