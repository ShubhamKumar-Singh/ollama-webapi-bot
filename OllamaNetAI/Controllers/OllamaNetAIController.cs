using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace OllamaNetAI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OllamaNetAIController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public OllamaNetAIController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpPost("ask")]
        public async Task<IActionResult> AskModel([FromBody] PromptRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
                return BadRequest("Prompt is required.");

            var ollamaRequest = new
            {
                model = "llama3.2", // Update this to your downloaded model
                prompt = request.Prompt,
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync("http://localhost:11434/api/generate", ollamaRequest);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, $"Ollama Error: {error}");
            }

            var json = await response.Content.ReadAsStringAsync();

            // Extract the "response" field
            using var doc = JsonDocument.Parse(json);
            string modelResponse = doc.RootElement.GetProperty("response").GetString();

            return Ok(modelResponse);
        }
    }
    public class PromptRequest
    {
        public string Prompt { get; set; }
    }
}
