using Dapper;
using EhkiHealth.BusinessLayer.DTO.ChangePassword;
using EhkiHealth.BusinessLayer.DTO.Notification;
using EhkiHealth.BusinessLayer.DTO.Patient;
using EhkiHealth.BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using EhkiHealth.DataAccessLayer.Interfaces;
namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly NotificationService _notificationService;
        private readonly IPatientRepository _patientRepository;
        public PatientController(IConfiguration configuration,NotificationService notificationService,IPatientRepository patientRepository)
        {
            _configuration = configuration;
            _notificationService = notificationService;
            _patientRepository = patientRepository;
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );
        }

        [HttpPost("register-device")]
        public async Task<IActionResult> RegisterDevice([FromBody] PatientRegisterRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AppUuid))
                return BadRequest(new { message = "AppUuid is required" });

            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Password is required" });

            if (string.IsNullOrWhiteSpace(dto.Nickname))
                return BadRequest(new { message = "الاسم مطلوب" });

            var nickname = dto.Nickname.Trim();

            using var connection = CreateConnection();

            var existingPatient = await connection.QueryFirstOrDefaultAsync<int?>(
                "SELECT patient_id FROM patients WHERE app_uuid = @AppUuid",
                new { dto.AppUuid }
            );

            if (existingPatient != null)
                return BadRequest(new { message = "This device is already registered" });

            var nicknameExists = await connection.QueryFirstOrDefaultAsync<int>(
                @"
                SELECT COUNT(1)
                FROM patients
                WHERE LOWER(LTRIM(RTRIM(nickname))) = LOWER(LTRIM(RTRIM(@Nickname)))
                ",
                new { Nickname = nickname }
            );

            if (nicknameExists > 0)
                return BadRequest(new { message = "هذا الاسم مستخدم بالفعل، اختر اسمًا آخر" });

            var passwordHash = HashPassword(dto.Password);
            var recoveryCode = GenerateRecoveryCode();
            var newPatient = await connection.QuerySingleAsync<PatientLoginResponse>(
                @"
               INSERT INTO patients(app_uuid, nickname, avatar, password_hash, recovery_code, created_at, last_active_at)
                OUTPUT 
                    INSERTED.patient_id AS PatientId,
                    INSERTED.nickname AS Nickname,
                    INSERTED.avatar AS Avatar
                VALUES(@AppUuid, @Nickname, N'', @PasswordHash, @RecoveryCode, GETDATE(), GETDATE())
                ",
                new
                {
                    dto.AppUuid,
                    Nickname = nickname,
                    PasswordHash = passwordHash,
                    RecoveryCode = recoveryCode
                }
            );
            await _notificationService.CreateNotificationAsync(new CreateNotificationDTO
            {
                UserId = newPatient.PatientId.ToString(),
                UserType = "Patient",
                Title = "كود استرجاع الحساب",
                Message = $"احتفظ بهذا الكود لاسترجاع حسابك عند تغيير الجهاز: {recoveryCode}",
                NotificationType = "account_recovery_code"
            });
            return Ok(newPatient);
        }

        [HttpPost("login-device")]
        public async Task<IActionResult> LoginDevice([FromBody] PatientLoginRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AppUuid))
                return BadRequest(new { message = "AppUuid is required" });

            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Password is required" });

            using var connection = CreateConnection();

            var patient = await connection.QueryFirstOrDefaultAsync<PatientDbModel>(
                @"
                SELECT 
                    patient_id AS PatientId,
                    nickname AS Nickname,
                    avatar AS Avatar,
                    password_hash AS PasswordHash
                FROM patients
                WHERE app_uuid = @AppUuid
                ",
                new { dto.AppUuid }
            );

            if (patient == null)
                return NotFound(new { message = "Patient not registered on this device" });

            if (patient.PasswordHash != HashPassword(dto.Password))
                return Unauthorized(new { message = "Wrong password" });

            await connection.ExecuteAsync(
                @"
                UPDATE patients
                SET last_active_at = GETDATE()
                WHERE patient_id = @PatientId
                ",
                new { patient.PatientId }
            );

            return Ok(new PatientLoginResponse
            {
                PatientId = patient.PatientId,
                Nickname = patient.Nickname,
                Avatar = patient.Avatar
            });
        }

        [HttpPost("check-device")]
        public async Task<IActionResult> CheckDevice([FromBody] DeviceCheckRequest dto)
        {
            using var connection = CreateConnection();

            var exists = await connection.QueryFirstOrDefaultAsync<int?>(
                "SELECT patient_id FROM patients WHERE app_uuid = @AppUuid",
                new { dto.AppUuid }
            );

            return Ok(new
            {
                exists = exists != null
            });
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePatientPasswordDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AppUuid))
                return BadRequest(new { message = "AppUuid is required" });

            if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
                return BadRequest(new { message = "كلمة المرور الحالية مطلوبة" });

            if (string.IsNullOrWhiteSpace(dto.NewPassword))
                return BadRequest(new { message = "كلمة المرور الجديدة مطلوبة" });

            if (dto.NewPassword.Length < 8)
                return BadRequest(new { message = "كلمة المرور الجديدة يجب أن تكون 8 أحرف على الأقل" });

            using var connection = CreateConnection();

            var patient = await connection.QueryFirstOrDefaultAsync<PatientDbModel>(
                @"
                SELECT 
                    patient_id AS PatientId,
                    nickname AS Nickname,
                    avatar AS Avatar,
                    password_hash AS PasswordHash
                FROM patients
                WHERE app_uuid = @AppUuid
                ",
                new { dto.AppUuid }
            );

            if (patient == null)
                return NotFound(new { message = "المريض غير موجود" });

            var currentPasswordHash = HashPassword(dto.CurrentPassword);

            if (patient.PasswordHash != currentPasswordHash)
                return BadRequest(new { message = "كلمة المرور الحالية غير صحيحة" });

            var newPasswordHash = HashPassword(dto.NewPassword);

            await connection.ExecuteAsync(
                @"
                UPDATE patients
                SET password_hash = @PasswordHash,
                    last_active_at = GETDATE()
                WHERE patient_id = @PatientId
                ",
                new
                {
                    PasswordHash = newPasswordHash,
                    patient.PatientId
                }
            );

            return Ok(new { message = "تم تغيير كلمة المرور بنجاح" });
        }
        [HttpPost("recover-account")]
        public async Task<IActionResult> RecoverAccount([FromBody] RecoverAccountRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AppUuid))
                return BadRequest(new { message = "AppUuid is required" });

            if (string.IsNullOrWhiteSpace(dto.RecoveryCode))
                return BadRequest(new { message = "كود الاسترجاع مطلوب" });

            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "كلمة المرور مطلوبة" });

            using var connection = CreateConnection();

            var passwordHash = HashPassword(dto.Password);

            var patient = await connection.QueryFirstOrDefaultAsync<PatientLoginResponse>(
                @"
        SELECT
            patient_id AS PatientId,
            nickname AS Nickname,
            avatar AS Avatar
        FROM patients
        WHERE recovery_code = @RecoveryCode
        AND password_hash = @PasswordHash
        ",
                new
                {
                    RecoveryCode = dto.RecoveryCode.Trim().ToUpper(),
                    PasswordHash = passwordHash
                }
            );

            if (patient == null)
            {
                return BadRequest(new
                {
                    message = "كود الاسترجاع أو كلمة المرور غير صحيحة"
                });
            }

            await connection.ExecuteAsync(
                @"
        UPDATE patients
        SET app_uuid = @AppUuid,
            last_active_at = GETDATE()
        WHERE patient_id = @PatientId
        ",
                new
                {
                    dto.AppUuid,
                    patient.PatientId
                }
            );

            return Ok(patient);
        }
        [HttpPut("change-password/{patientId}")]
        public async Task<IActionResult> ChangePassword(
    int patientId,
    [FromBody] ChangePasswordDTO dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                return BadRequest("كلمة المرور الجديدة غير متطابقة");

            var result = await _patientRepository.ChangePasswordAsync(patientId, dto);

            if (!result)
                return BadRequest("كلمة المرور الحالية غير صحيحة");

            return Ok("تم تغيير كلمة المرور بنجاح");
        }
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
        private static string GenerateRecoveryCode()
        {
            return Guid.NewGuid()
                .ToString("N")
                .Substring(0, 8)
                .ToUpper();
        }

        public class DeviceCheckRequest
        {
            public string AppUuid { get; set; } = "";
        }
    }

    public class PatientRegisterRequest
    {
        public string AppUuid { get; set; } = "";
        public string Nickname { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class PatientLoginRequest
    {
        public string AppUuid { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class PatientLoginResponse
    {
        public int PatientId { get; set; }
        public string Nickname { get; set; } = "";
        public string Avatar { get; set; } = "";
    }

    public class PatientDbModel
    {
        public int PatientId { get; set; }
        public string Nickname { get; set; } = "";
        public string Avatar { get; set; } = "";
        public string PasswordHash { get; set; } = "";
    }

}