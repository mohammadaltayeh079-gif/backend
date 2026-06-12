using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.Interfaces;
using EhkiHealth.BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace EhkiHealth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorRegistrationRequestController : ControllerBase
    {
        private readonly EmailService _emailService;
        private readonly IDoctorRegistrationRequestRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public DoctorRegistrationRequestController(IDoctorRegistrationRequestRepository repository,IWebHostEnvironment environment,EmailService emailService)
        {
            _repository = repository;
            _environment = environment;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRequest([FromForm] CreateDoctorRegistrationRequestDTO dto)
        {
            try
            {
                dto.Email = dto.Email.Trim().ToLower();
                //نظفت الايميل
                if (!Regex.IsMatch(dto.Email,@"^[a-zA-Z0-9._%+-]+@gmail\.com$"))
                {
                    return BadRequest(new
                    {
                        message = "يجب استخدام بريد Gmail صحيح فقط"
                    });
                }
                //هيك اكدت انو الايميل طابق الفورم الصحيح
                bool emailExists =await _repository.EmailExistsAsync(dto.Email);

                if (emailExists)
                {
                    return BadRequest(new{message = "هذا البريد الإلكتروني مستخدم مسبقاً"});
                }

                string? imagePath = null;

                if (dto.ProfileImage != null)
                {
                    string uploadsFolder = Path.Combine(_environment.ContentRootPath,"wwwroot","uploads","doctor-profile-images");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    //انشاء ملفات السيرفر
                    string fileName = Guid.NewGuid().ToString() +Path.GetExtension(dto.ProfileImage.FileName);
                    //هون ولدت اسم جديد وفريد +جبت الامتداد ودمجت الاسم الجديد للصورة مع الامتداد

                    string filePath = Path.Combine(uploadsFolder,fileName);
                    //هون جبت الباث كامل للصورة والملف ودمجتهم
                    using (var stream = new FileStream(filePath,FileMode.Create))
                    {
                        await dto.ProfileImage.CopyToAsync(stream);
                    }
                    //مية مية هيك جبت filestream
                    imagePath =$"/uploads/doctor-profile-images/{fileName}";
                }

                var result =await _repository.CreateRequestAsync(dto,imagePath);
                //هيك خلص ارسلت للrepositoryالبيانات عشان تنحفظ
                int requestId = result.RequestId;//اخذت الrequestid 
                string verificationCode = result.VerificationCode;//اخذت ال كود التفعيل 

                await _emailService.SendDoctorVerificationCodeAsync(dto.Email,verificationCode);

                return Ok(new{message = "تم إرسال رمز التحقق إلى بريدك الإلكتروني.", requestId});
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyDoctorEmailDTO dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Email) ||string.IsNullOrWhiteSpace(dto.Code))
                {
                    return BadRequest(new
                    {
                        message = "Email and verification code are required."
                    });
                }

                bool verified = await _repository.VerifyEmailCodeAsync(dto.Email,dto.Code);//ارسلته للrepository عشان يتحقق منه هو 

                if (!verified)
                {
                    return BadRequest(new{message = "كود التحقق غير صحيح أو منتهي الصلاحية"});
                }

                return Ok(new{message = "تم التحقق من البريد الإلكتروني. الطلب الآن بانتظار موافقة الأدمن."});
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}