using EhkiHealth.BusinessLayer.DTO.ChangePassword;
using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.Services;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace EhkiHealth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly DoctorService _doctorService;
        private readonly JwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public DoctorController(
            DoctorService doctorService,
            JwtService jwtService,
            IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _doctorService = doctorService;
            _jwtService = jwtService;
            _configuration = configuration;
            _environment = environment;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] DoctorLoginDTO dto)
        {
            try
            {
                var doctor = await _doctorService.LoginAsync(dto);

                if (doctor == null)
                    return Unauthorized("Invalid email or password");

                string token = _jwtService.GenerateDoctorToken(doctor);

                return Ok(new DoctorLoginResponseDTO
                {
                    DoctorId = doctor.DoctorId,
                    FullNameAr = doctor.FullNameAr,
                    Email = doctor.Email,
                    Specialty = doctor.Specialty,
                    Token = token
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleDoctorLoginDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.IdToken))
                {
                    return BadRequest(new { message = "Google token is required" });
                }

                var payload = await GoogleJsonWebSignature.ValidateAsync(dto.IdToken);

                string email = payload.Email.Trim().ToLower();

                if (!payload.EmailVerified)
                {
                    return Unauthorized(new { message = "Google email is not verified" });
                }

                var doctor = await _doctorService.GetDoctorByEmailAsync(email);

                if (doctor == null)
                {
                    return Unauthorized(new
                    {
                        message = "هذا الحساب غير مسجل كدكتور في منصة احكِ"
                    });
                }

                if (!doctor.IsActive)
                {
                    return Unauthorized(new { message = "حساب الدكتور غير مفعل" });
                }

                string token = _jwtService.GenerateDoctorToken(doctor);

                return Ok(new DoctorLoginResponseDTO
                {
                    DoctorId = doctor.DoctorId,
                    FullNameAr = doctor.FullNameAr,
                    Email = doctor.Email,
                    Specialty = doctor.Specialty,
                    Token = token
                });
            }
            catch
            {
                return Unauthorized(new { message = "Invalid Google token" });
            }
        }

        [HttpGet("{doctorId}")]
        public async Task<IActionResult> GetDoctorById(int doctorId)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(doctorId);

            if (doctor == null)
                return NotFound("Doctor not found");

            return Ok(doctor);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDoctors()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            return Ok(doctors);
        }

        [HttpGet("{doctorId}/reviews")]
        public async Task<IActionResult> GetDoctorReviews(int doctorId)
        {
            var reviews = await _doctorService.GetDoctorReviewsAsync(doctorId);
            return Ok(reviews);
        }

        [HttpGet("{doctorId}/average-rating")]
        public async Task<IActionResult> GetDoctorAverageRating(int doctorId)
        {
            var average = await _doctorService.GetDoctorAverageRatingAsync(doctorId);
            return Ok(average);
        }

        [Authorize(Roles = "Doctor")]
        [HttpPut]
        public async Task<IActionResult> UpdateDoctor([FromBody] UpdateDoctorDTO dto)
        {
            var result = await _doctorService.UpdateDoctorAsync(dto);

            if (!result)
                return BadRequest("Update failed");

            return Ok("Doctor updated successfully");
        }

        [HttpGet("{doctorId}/patients")]
        public async Task<IActionResult> GetDoctorPatients(int doctorId)
        {
            var patients = await _doctorService.GetDoctorPatientsAsync(doctorId);
            return Ok(patients);
        }

        [HttpGet("{doctorId}/course-patients")]
        public async Task<IActionResult> GetDoctorCoursePatients(int doctorId)
        {
            var patients = await _doctorService.GetDoctorCoursePatientsAsync(doctorId);
            return Ok(patients);
        }

        [HttpGet("{doctorId}/plan-patients")]
        public async Task<IActionResult> GetDoctorPlanPatients(int doctorId)
        {
            var patients = await _doctorService.GetDoctorPlanPatientsAsync(doctorId);
            return Ok(patients);
        }

        [HttpGet("{doctorId}/session-patients")]
        public async Task<IActionResult> GetDoctorSessionPatients(int doctorId)
        {
            var patients = await _doctorService.GetDoctorSessionPatientsAsync(doctorId);
            return Ok(patients);
        }

        [HttpPut("{doctorId}/intro-video")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadIntroVideo(
    int doctorId,
    [FromForm] UploadIntroVideoRequest request)
        {
            var video = request.Video;

            if (video == null || video.Length == 0)
                return BadRequest("Video is required");

            string uploadsFolder = Path.Combine(
                _environment.ContentRootPath,
                "wwwroot",
                "uploads",
                "doctor-intro-videos"
            );

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(video.FileName);
            string filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await video.CopyToAsync(stream);
            }

            string dbPath = $"/uploads/doctor-intro-videos/{fileName}";

            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );

            string sql = @"
        UPDATE doctors
        SET intro_video_path = @VideoPath
        WHERE doctor_id = @DoctorId
    ";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@VideoPath", dbPath);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
                return NotFound("Doctor not found");

            return Ok(new
            {
                message = "Intro video uploaded successfully",
                introVideoPath = dbPath
            });
        }
        [HttpPut("change-password/{doctorId}")]
        public async Task<IActionResult> ChangePassword(
    int doctorId,
    [FromBody] ChangePasswordDTO dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                return BadRequest("كلمة المرور الجديدة غير متطابقة");

            var result = await _doctorService.ChangePasswordAsync(doctorId, dto);

            if (!result)
                return BadRequest("كلمة المرور الحالية غير صحيحة");

            return Ok("تم تغيير كلمة المرور بنجاح");
        }

        public class UploadIntroVideoRequest
        {
            public IFormFile Video { get; set; }
        }
    }
}