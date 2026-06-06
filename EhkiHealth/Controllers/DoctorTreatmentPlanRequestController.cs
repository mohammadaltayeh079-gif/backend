using EhkiHealth.BusinessLayer.DTO.DoctorTreatmentPlanRequest;
using EhkiHealth.BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EhkiHealth.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorTreatmentPlanRequestController : ControllerBase
    {
        private readonly DoctorTreatmentPlanRequestService _service;

        public DoctorTreatmentPlanRequestController(
            DoctorTreatmentPlanRequestService service)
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
        public async Task<IActionResult> Create(
    [FromBody] CreateDoctorTreatmentPlanRequestDTO dto)
        {
            try
            {
                dto.DoctorId = GetCurrentDoctorId();

                int id = await _service.CreateTreatmentPlanRequestAsync(dto);

                return Ok(new
                {
                    message = "Treatment plan request created successfully.",
                    planRequestId = id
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
            var plan = await _service.GetByIdAsync(id);

            if (plan == null)
                return NotFound(new { message = "Treatment plan request not found." });

            return Ok(plan);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var plans = await _service.GetAllAsync();
            return Ok(plans);
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var plans = await _service.GetByDoctorIdAsync(doctorId);
            return Ok(plans);
        }

        [HttpPut("items/{itemId}/complete")]
        public async Task<IActionResult> CompletePlanItemContent(
            int itemId,
            [FromForm] UpdateTreatmentPlanItemContentDTO dto)
        {
            try
            {
                var result = await _service.CompleteItemAsync(itemId, dto);

                if (!result)
                    return NotFound(new { message = "Item not found." });

                return Ok(new { message = "Item completed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/publish")]
        public async Task<IActionResult> Publish(int id)
        {
            try
            {
                int doctorId = GetCurrentDoctorId();

                var result = await _service.PublishPlanAsync(id, doctorId);

                if (!result)
                {
                    return BadRequest(new
                    {
                        message = "Treatment plan must be Approved before publishing, or it was not found."
                    });
                }

                return Ok(new { message = "Treatment plan published successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("published")]
        public async Task<IActionResult> GetPublishedPlans()
        {
            var plans = await _service.GetAllAsync();

            var publishedPlans = plans.Where(p =>
                p.Status != null &&
                p.Status.ToLower() == "published"
            );

            return Ok(publishedPlans);
        }

        [AllowAnonymous]
        [HttpGet("published/{id}")]
        public async Task<IActionResult> GetPublishedPlanById(int id)
        {
            var plan = await _service.GetByIdAsync(id);

            if (plan == null)
                return NotFound();

            if (plan.Status == null || plan.Status.ToLower() != "published")
                return NotFound();

            return Ok(plan);
        }

        [HttpPost("{id}/upload-image")]
        public async Task<IActionResult> UploadImage(
            int id,
            [FromForm] UploadTreatmentPlanImageDTO dto)
        {
            try
            {
                if (dto.Image == null || dto.Image.Length == 0)
                    return BadRequest(new { message = "Image is required." });

                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "treatment-plan-images"
                );

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileName = $"{Guid.NewGuid()}_{dto.Image.FileName}";
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                string relativePath = $"/uploads/treatment-plan-images/{fileName}";

                bool updated = await _service.UpdatePlanImageAsync(id, relativePath);

                if (!updated)
                    return NotFound(new { message = "Plan not found." });

                return Ok(new
                {
                    message = "Image uploaded successfully.",
                    imagePath = relativePath
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("items/{itemId}/unlock")]
        public async Task<IActionResult> UnlockItem(int itemId)
        {
            try
            {
                var result = await _service.UnlockItemAsync(itemId);

                if (!result)
                    return NotFound(new { message = "Item not found." });

                return Ok(new { message = "Item unlocked successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("unlock-item-for-patient")]
        public async Task<IActionResult> UnlockItemForPatient(
            [FromBody] UnlockTreatmentPlanItemForPatientDTO dto)
        {
            try
            {
                int doctorId = GetCurrentDoctorId();

                var result = await _service.UnlockItemForPatientAsync(
                    dto.SubscriptionId,
                    dto.ItemId,
                    doctorId
                );

                if (!result)
                    return BadRequest(new { message = "Failed to unlock item." });

                return Ok(new { message = "Item unlocked for patient successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("unlock-stage-for-patient")]
        public async Task<IActionResult> UnlockStageForPatient(
            [FromBody] UnlockTreatmentPlanStageForPatientDTO dto)
        {
            try
            {
                int doctorId = GetCurrentDoctorId();

                var result = await _service.UnlockStageForPatientAsync(
                    dto.SubscriptionId,
                    dto.StageId,
                    doctorId
                );

                if (!result)
                    return BadRequest(new { message = "Failed to unlock stage." });

                return Ok(new { message = "Stage unlocked for patient successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{planId}/patients")]
        public async Task<IActionResult> GetPatientsByPlanId(int planId)
        {
            try
            {
                int doctorId = GetCurrentDoctorId();

                var patients = await _service.GetPatientsByPlanIdAsync(
                    planId,
                    doctorId
                );

                return Ok(patients);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("patient-progress/{planId}/{patientId}")]
        public async Task<IActionResult> GetPatientProgressForDoctor(
            int planId,
            int patientId)
        {
            try
            {
                int doctorId = GetCurrentDoctorId();

                var progress = await _service.GetPatientProgressAsync(
                    planId,
                    patientId,
                    doctorId
                );

                if (progress == null)
                    return NotFound(new { message = "Patient progress not found." });

                return Ok(progress);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpGet("patient-my-progress/{planId}/{patientId}")]
        public async Task<IActionResult> GetMyProgressForPatient(
            int planId,
            int patientId)
        {
            try
            {
                var progress = await _service.GetPatientProgressForPatientAsync(
                    planId,
                    patientId
                );

                if (progress == null)
                    return NotFound(new { message = "Progress not found." });

                return Ok(progress);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPut("patient-complete-item/{planId}/{patientId}/{itemId}")]
        public async Task<IActionResult> CompleteItemForPatient(
            int planId,
            int patientId,
            int itemId)
        {
            try
            {
                bool result = await _service.CompleteItemForPatientAsync(
                    planId,
                    patientId,
                    itemId
                );

                if (!result)
                    return BadRequest(new { message = "Failed to complete item." });

                return Ok(new { message = "Item completed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}