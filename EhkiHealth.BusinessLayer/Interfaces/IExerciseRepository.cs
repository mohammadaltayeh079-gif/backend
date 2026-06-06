using EhkiHealth.BusinessLayer.DTO.Exercise;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EhkiHealth.BusinessLayer.Interfaces
{
    public interface IExerciseRepository
    {
        Task<int> CreateExerciseAsync(CreateExerciseDTO createExerciseDTO);

        Task<IEnumerable<ExerciseResponseDTO>> GetAllExercisesAsync();

        Task<ExerciseDetailsDTO?> GetExerciseByIdAsync(int exerciseId);

   

    }
}
