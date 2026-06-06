using EhkiHealth.BusinessLayer.DTO.TreatmentPlan;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TreatmentPlanController : ControllerBase
    {
        private readonly ITreatmentPlanService _treatmentPlanService;

        public TreatmentPlanController(ITreatmentPlanService treatmentPlanService)
        {
            _treatmentPlanService = treatmentPlanService;
        }

        // 🔹 Create Treatment Plan
        [HttpPost]
        public async Task<IActionResult> CreateTreatmentPlan(
            [FromBody] CreateTreatmentPlanDTO dto)
        {
            var result = await _treatmentPlanService.CreateTreatmentPlanAsync(dto);
            return Ok(new { PlanId = result });
        }

        // 🔹 Get all treatment plans
        [HttpGet]
        public async Task<IActionResult> GetAllTreatmentPlans()
        {
            var result = await _treatmentPlanService.GetAllTreatmentPlansAsync();
            return Ok(result);
        }

        // 🔹 Get treatment plan by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTreatmentPlanById(int id)
        {
            var result = await _treatmentPlanService.GetTreatmentPlanByIdAsync(id);

            if (result == null)
                return NotFound("Treatment plan not found");

            return Ok(result);
        }

        // 🔹 Subscribe to plan
        [HttpPost("subscribe")]
        public async Task<IActionResult> SubscribeToPlan(
            [FromBody] SubscribeTreatmentPlanDTO dto)
        {
            var result = await _treatmentPlanService.SubscribeToPlanAsync(dto);
            return Ok(new { SubscriptionId = result });
        }

        // 🔹 Get patient subscriptions
        [HttpGet("patient/{patientId}/subscriptions")]
        public async Task<IActionResult> GetPatientSubscriptions(int patientId)
        {
            var result = await _treatmentPlanService.GetPatientSubscriptionsAsync(patientId);
            return Ok(result);
        }
    }
}