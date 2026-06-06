using EhkiHealth.BusinessLayer.DTO.Exercise;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExerciseController : ControllerBase
    {
        private readonly IExerciseService _exerciseService;

        public ExerciseController(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateExercise([FromBody] CreateExerciseDTO dto)
        {
            var result = await _exerciseService.CreateExerciseAsync(dto);
            return Ok(new { ExerciseId = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllExercises()
        {
            var result = await _exerciseService.GetAllExercisesAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExerciseById(int id)
        {
            var result = await _exerciseService.GetExerciseByIdAsync(id);
            if (result == null)
                return NotFound("Exercise not found");
            return Ok(result);
        }
    }
}