using EhkiHealth.BusinessLayer.DTO.Admin;
using EhkiHealth.BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AdminService _adminService;
        private readonly JwtService _jwtService;

        public AdminController(
            AdminService adminService,
            JwtService jwtService)
        {
            _adminService = adminService;
            _jwtService = jwtService;
        }

        private int GetCurrentAdminId()
        {
            return int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AdminLoginDTO dto)
        {
            try
            {
                var admin = await _adminService.LoginAsync(dto);

                if (admin == null)
                    return Unauthorized("Invalid email or password");

                string token = _jwtService.GenerateAdminToken(admin);

                return Ok(new AdminLoginResponseDTO
                {
                    AdminId = admin.AdminId,
                    FullName = admin.FullName,
                    Email = admin.Email,
                    Token = token
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new
                {
                    message = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("doctor-requests/pending")]
        public async Task<IActionResult> GetPendingDoctorRequests()
        {
            var requests = await _adminService.GetPendingRequestsAsync();
            return Ok(requests);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("doctor-requests/{requestId}")]
        public async Task<IActionResult> GetDoctorRequestById(int requestId)
        {
            var request = await _adminService.GetRequestByIdAsync(requestId);

            if (request == null)
                return NotFound("Request not found");

            return Ok(request);
        }

        //[Authorize(Roles = "Admin")]
        [HttpPost("doctor-requests/{requestId}/approve")]
        public async Task<IActionResult> ApproveDoctorRequest(int requestId)
        {
            try
            {
                int adminId = GetCurrentAdminId();

                var result = await _adminService.ApproveDoctorRequestAsync(
                    requestId,
                    adminId
                );

                if (!result)
                    return BadRequest("Approve failed");

                return Ok("Doctor request approved successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("doctor-requests/{requestId}/reject")]
        public async Task<IActionResult> RejectDoctorRequest(
            int requestId,
            [FromQuery] string reason)
        {
            int adminId = GetCurrentAdminId();

            var result = await _adminService.RejectDoctorRequestAsync(
                requestId,
                adminId,
                reason
            );

            if (!result)
                return BadRequest("Reject failed");

            return Ok("Doctor request rejected successfully");
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("dashboard-stats")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var stats = await _adminService.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }

}