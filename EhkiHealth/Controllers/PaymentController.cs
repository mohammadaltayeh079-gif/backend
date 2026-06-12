using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EhkiHealth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public PaymentController(
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreatePayPalOrderRequest request)
        {
            try
            {
                var accessToken = await GetAccessToken();

                var baseUrl = _configuration["PayPal:BaseUrl"];
                var client = _httpClientFactory.CreateClient();

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var orderBody = new
                {
                    intent = "CAPTURE",
                    purchase_units = new[]
                    {
                        new
                        {
                            amount = new
                            {
                                currency_code = request.Currency ?? "USD",
                                value = request.Amount.ToString("0.00")
                            }
                        }
                    },
                    application_context = new
                    {
                        return_url = request.ReturnUrl ?? "ahkiapp54://paypal-success",
                        cancel_url = request.CancelUrl ?? "ahkiapp54://paypal-cancel"
                    }
                };

                var json = JsonSerializer.Serialize(orderBody);

                var response = await client.PostAsync(
                    $"{baseUrl}/v2/checkout/orders",
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return BadRequest(responseText);

                using var doc = JsonDocument.Parse(responseText);

                var orderId = doc.RootElement.GetProperty("id").GetString();

                var approvalUrl = doc.RootElement
                    .GetProperty("links")
                    .EnumerateArray()
                    .FirstOrDefault(link =>
                        link.GetProperty("rel").GetString() == "approve")
                    .GetProperty("href")
                    .GetString();

                return Ok(new
                {
                    orderId,
                    approvalUrl
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "حدث خطأ أثناء إنشاء عملية الدفع",
                    error = ex.Message
                });
            }
        }

        [HttpPost("capture-order/{orderId}")]
        public async Task<IActionResult> CaptureOrder(string orderId)
        {
            try
            {
                var accessToken = await GetAccessToken();

                var baseUrl = _configuration["PayPal:BaseUrl"];
                var client = _httpClientFactory.CreateClient();

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await client.PostAsync(
                    $"{baseUrl}/v2/checkout/orders/{orderId}/capture",
                    new StringContent("{}", Encoding.UTF8, "application/json")
                );

                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return BadRequest(responseText);

                return Ok(new
                {
                    message = "تم الدفع بنجاح",
                    paypalResponse = responseText
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "حدث خطأ أثناء تأكيد الدفع",
                    error = ex.Message
                });
            }
        }

        private async Task<string> GetAccessToken()
        {
            var clientId = _configuration["PayPal:ClientId"];
            var secret = _configuration["PayPal:Secret"];
            var baseUrl = _configuration["PayPal:BaseUrl"];

            var client = _httpClientFactory.CreateClient();

            var authToken = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{secret}")
            );

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", authToken);

            var response = await client.PostAsync(
                $"{baseUrl}/v1/oauth2/token",
                new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "client_credentials")
                })
            );

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseText);

            using var doc = JsonDocument.Parse(responseText);

            return doc.RootElement.GetProperty("access_token").GetString()!;
        }
    }

    public class CreatePayPalOrderRequest
    {
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? ReturnUrl { get; set; }
        public string? CancelUrl { get; set; }
    }
}