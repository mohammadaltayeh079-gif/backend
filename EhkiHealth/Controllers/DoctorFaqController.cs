using EhkiHealth.BusinessLayer.DTO.DoctorFaq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EhkiHealth.PresentationLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorFaqController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public DoctorFaqController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("{doctorId}")]
        public async Task<IActionResult> GetByDoctorId(int doctorId)
        {
            var list = new List<DoctorFaqDTO>();

            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );

            var sql = @"
                SELECT faq_id, doctor_id, question, answer
                FROM doctor_faqs
                WHERE doctor_id = @DoctorId
                ORDER BY faq_id DESC
            ";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@DoctorId", doctorId);

            await connection.OpenAsync();

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new DoctorFaqDTO
                {
                    FaqId = Convert.ToInt32(reader["faq_id"]),
                    DoctorId = Convert.ToInt32(reader["doctor_id"]),
                    Question = reader["question"].ToString() ?? "",
                    Answer = reader["answer"].ToString() ?? ""
                });
            }

            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDoctorFaqDTO dto)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );

            var sql = @"
                INSERT INTO doctor_faqs
                (doctor_id, question, answer)
                VALUES
                (@DoctorId, @Question, @Answer)
            ";

            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue("@DoctorId", dto.DoctorId);
            command.Parameters.AddWithValue("@Question", dto.Question);
            command.Parameters.AddWithValue("@Answer", dto.Answer);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok(new { message = "FAQ added successfully" });
        }

        [HttpDelete("{faqId}")]
        public async Task<IActionResult> Delete(int faqId)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );

            var sql = @"
                DELETE FROM doctor_faqs
                WHERE faq_id = @FaqId
            ";

            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@FaqId", faqId);

            await connection.OpenAsync();

            await command.ExecuteNonQueryAsync();

            return Ok(new { message = "FAQ deleted successfully" });
        }
    }
}