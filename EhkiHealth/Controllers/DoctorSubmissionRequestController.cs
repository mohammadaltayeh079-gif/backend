using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EhkiHealth.BusinessLayer.DTO.DoctorSubmissionRequest;
using EhkiHealth.BusinessLayer.Services;

namespace EhkiHealth.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorSubmissionRequestController : ControllerBase
    {
        private readonly DoctorSubmissionRequestService _service;

        public DoctorSubmissionRequestController(
            DoctorSubmissionRequestService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateDoctorSubmissionRequestDTO dto)
        {
            try
            {
                int id =
                    await _service.CreateSubmissionRequestAsync(dto);

                return Ok(new
                {
                    message = "Submission request created successfully.",
                    requestId = id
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

        [HttpPut("review/{id}")]
        public async Task<IActionResult> Review(
            int id,
            [FromBody] ReviewDoctorSubmissionRequestDTO dto)
        {
            try
            {
                bool updated =
                    await _service.ReviewRequestAsync(id, dto);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Submission request not found."
                    });
                }

                return Ok(new
                {
                    message = "Request reviewed successfully."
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
            var request =
                await _service.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound(new
                {
                    message = "Submission request not found."
                });
            }

            return Ok(request);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var requests =
                await _service.GetAllAsync();

            return Ok(requests);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var requests =
                await _service.GetByDoctorIdAsync(doctorId);

            return Ok(requests);
        }
    }
}