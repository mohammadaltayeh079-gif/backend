using EhkiHealth.BusinessLayer.DTO.DoctorCourseRequest;
using EhkiHealth.BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EhkiHealth.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorCourseRequestController : ControllerBase
    {
        private readonly DoctorCourseRequestService _service;

        public DoctorCourseRequestController(DoctorCourseRequestService service)
        {
            _service = service;
        }

        private int GetCurrentDoctorId()
        {
            var doctorIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("nameid")?.Value
                ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(doctorIdClaim))
            {
                throw new Exception("Doctor id was not found in token.");
            }

            return int.Parse(doctorIdClaim);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDoctorCourseRequestDTO dto)
        {
            try
            {
                int doctorId = GetCurrentDoctorId();

                dto.DoctorId = doctorId;

                int id = await _service.CreateCourseRequestAsync(dto);

                return Ok(new
                {
                    message = "Course request created successfully.",
                    courseRequestId = id
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("{id}/upload-image")]
        public async Task<IActionResult> UploadImage(
    int id,
    [FromForm] UploadCourseImageDTO dto)
        {
            try
            {
                if (dto.Image == null || dto.Image.Length == 0)
                {
                    return BadRequest(new
                    {
                        message = "Image is required."
                    });
                }

                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "course-images"
                );

                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string fileName =
                    $"{Guid.NewGuid()}_{dto.Image.FileName}";

                string filePath =
                    Path.Combine(uploadsFolder, fileName);

                using (FileStream stream =
                    new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                string relativePath =
                    $"/uploads/course-images/{fileName}";

                bool updated =
                    await _service.UpdateCourseImageAsync(
                        id,
                        relativePath
                    );

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Course not found."
                    });
                }

                return Ok(new
                {
                    message = "Image uploaded successfully.",
                    imagePath = relativePath
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var course = await _service.GetByIdAsync(id);

            if (course == null)
            {
                return NotFound(new
                {
                    message = "Course request not found."
                });
            }

            return Ok(course);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _service.GetAllAsync();
            return Ok(courses);
        }
        [AllowAnonymous]
        [HttpGet("published")]
        public async Task<IActionResult> GetPublishedCourses()
        {
            var courses = await _service.GetAllAsync();

            var publishedCourses =
                courses.Where(c =>
                    c.Status != null &&
                    c.Status.ToLower() == "published"
                );

            return Ok(publishedCourses);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var courses = await _service.GetByDoctorIdAsync(doctorId);
            return Ok(courses);
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _service.ApproveAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Course request not found."
                });
            }

            return Ok(new
            {
                message = "Course request approved successfully."
            });
        }

        [HttpPut("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _service.RejectAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Course request not found."
                });
            }

            return Ok(new
            {
                message = "Course request rejected successfully."
            });
        }

        [HttpPut("{id}/publish")]
        public async Task<IActionResult> Publish(int id)
        {
            var result = await _service.PublishAsync(id);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Course request not found."
                });
            }

            return Ok(new
            {
                message = "Course published successfully."
            });
        }

        [HttpGet("doctor/{doctorId}/published-count")]
        public async Task<IActionResult> GetPublishedCoursesCount(int doctorId)
        {
            int count = await _service.GetPublishedCoursesCountAsync(doctorId);
            return Ok(count);
        }
        [AllowAnonymous]
        [HttpGet("published/{id}")]
        public async Task<IActionResult> GetPublishedCourseById(int id)
        {
            var course = await _service.GetByIdAsync(id);

            if (course == null)
            {
                return NotFound(new
                {
                    message = "Course not found."
                });
            }

            if (course.Status == null || course.Status.ToLower() != "published")
            {
                return NotFound(new
                {
                    message = "Course is not published."
                });
            }

            return Ok(course);
        }
    }
}