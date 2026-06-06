using EhkiHealth.BusinessLayer.DTO.Doctor;
using EhkiHealth.BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EhkiHealth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorRequestFileController : ControllerBase
    {
        private readonly IDoctorRegistrationRequestRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public DoctorRequestFileController(
            IDoctorRegistrationRequestRepository repository,
            IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile(
            [FromForm] int requestId,
            [FromForm] string fileType,
            IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "File is required." });

                string uploadsFolder = Path.Combine(_environment.ContentRootPath,"wwwroot","uploads","doctor-requests");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string fileName = $"{Guid.NewGuid()}_{file.FileName}";
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                string dbPath = $"/uploads/doctor-requests/{fileName}";

                var files = new List<CreateDoctorRequestFileDTO>
                {
                    new CreateDoctorRequestFileDTO
                    {
                        FileName = file.FileName,
                        FilePath = dbPath,
                        FileType = fileType
                    }
                };

                await _repository.AddRequestFilesAsync(requestId, files);

                return Ok(new
                {
                    message = "File uploaded successfully.",
                    filePath = dbPath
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
    }
}