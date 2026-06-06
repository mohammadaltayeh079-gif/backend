using EhkiHealth.BusinessLayer.DTO.Course;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDTO dto)
        {
            var result = await _courseService.CreateCourseAsync(dto);
            return Ok(new { CourseId = result });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var result = await _courseService.GetAllCoursesAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var result = await _courseService.GetCourseByIdAsync(id);
            if (result == null)
                return NotFound("Course not found");
            return Ok(result);
        }

        [HttpPut("{courseId}/videos-count")]
        public async Task<IActionResult> UpdateVideosCount(
            int courseId,
            [FromQuery] int count)
        {
            var result = await _courseService.UpdateVideosCountAsync(courseId, count);
            return Ok(result);
        }
    }
}