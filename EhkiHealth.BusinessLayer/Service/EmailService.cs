using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EhkiHealth.BusinessLayer.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public EmailService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task SendDoctorVerificationCodeAsync(string toEmail, string code)
        {
            string senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "";
            string senderName = _configuration["EmailSettings:SenderName"] ?? "Ehki Platform";
            string apiKey = _configuration["EmailSettings:BrevoApiKey"] ?? "";

            if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("Brevo email settings are missing.");

            var emailData = new
            {
                sender = new
                {
                    name = senderName,
                    email = senderEmail
                },
                to = new[]
                {
                    new
                    {
                        email = toEmail
                    }
                },
                subject = "كود التحقق من البريد الإلكتروني - احكِ",
                htmlContent = $@"
                    <div style='font-family:Arial; direction:rtl; text-align:right;'>
                        <h2>مرحباً بك في منصة احكِ</h2>
                        <p>كود التحقق الخاص بك هو:</p>
                        <h1 style='letter-spacing:4px;'>{code}</h1>
                        <p>الكود صالح لمدة 10 دقائق.</p>
                    </div>"
            };

            string json = JsonSerializer.Serialize(emailData);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.brevo.com/v3/smtp/email"
            );

            request.Headers.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            request.Headers.Add("api-key", apiKey);

            request.Content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"
            );

            using var response = await _httpClient.SendAsync(request);
            string responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"BREVO EMAIL ERROR: {response.StatusCode} - {responseBody}"
                );
            }
        }
    }
}