using EhkiHealth.BusinessLayer.DTO.Sessions;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : ControllerBase
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpPost("individual")]
        public async Task<IActionResult> CreateIndividualSession(
        [FromBody] CreateIndividualSessionDTO dto)
        {
            var result = await _sessionService.CreateIndividualSessionAsync(dto);
            var session = await _sessionService.GetSessionByIdAsync(result);

            return Ok(session);
        }
        [HttpPost("group")]
        

        

        [HttpGet("code/{sessionCode}")]
        public async Task<IActionResult> GetSessionByCode(string sessionCode)
        {
            var result = await _sessionService.GetSessionByCodeAsync(sessionCode);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPut("{sessionId}/start")]
        public async Task<IActionResult> StartSession(string sessionId)
        {
            var result = await _sessionService.StartSessionAsync(sessionId);
            return Ok(result);
        }

        [HttpPut("{sessionId}/end")]
        public async Task<IActionResult> EndSession(
            string sessionId,
            [FromBody] string reason)
        {
            var result = await _sessionService.EndSessionAsync(sessionId, reason);
            return Ok(result);
        }
        [HttpGet("{sessionId}")]
        public async Task<IActionResult> GetSessionById(string sessionId)
        {
            var result = await _sessionService.GetSessionByIdAsync(sessionId);

            if (result == null)
                return NotFound("Session not found");

            return Ok(result);
        }

        [HttpPost("join")]
        public async Task<IActionResult> JoinVoiceSession([FromBody] JoinVoiceSessionDTO dto)
        {
            Console.WriteLine("JOIN SESSION ID: " + dto.SessionId);
            Console.WriteLine("JOIN PATIENT ID: " + dto.PatientId);

            var result = await _sessionService.JoinVoiceSessionAsync(dto);

            if (result == null)
                return Unauthorized($"Not allowed. SessionId={dto.SessionId}, PatientId={dto.PatientId}");

            return Ok(result);
        }
        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetSessionsByPatientId(int patientId)
        {
            var result = await _sessionService.GetSessionsByPatientIdAsync(patientId);
            return Ok(result);
        }
    }
}