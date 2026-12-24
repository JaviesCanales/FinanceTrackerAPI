using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Nodes;

namespace FinanceTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AiController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpFactory;
        private readonly ILogger<AiController> _logger;
        public AiController(IConfiguration config, IHttpClientFactory httpFactory, ILogger<AiController> logger)
        {
            _config = config;
            _httpFactory = httpFactory;
            _logger = logger;
        }

        [HttpPost("suggest-category")]
        public async Task<IActionResult> SuggestCategory([FromBody] SuggestRequest request)
        {
            var apiKey = _config["Gemini:ApiKey"];
            //TODO 1
            if (string.IsNullOrWhiteSpace(request.Description))
            {
                return Ok(new { category = (string?)null });
            }
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return StatusCode(500, "something went wrong");
            }

            var prompt = $"suggest a category for a financial transaction, reply with a category name, no explanation or punctuation using the description: {request.Description}. make sure it exists in the category list, if not create one. Existing categories: {string.Join(",",request.Categories)}";

            //TODO 3
            var body = new
            {
                model = "gemini-3.5-flash-lite",
                input = prompt
            };

            var http = _httpFactory.CreateClient();
            http.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);

            //TODO 4

            var response = await http.PostAsJsonAsync("https://generativelanguage.googleapis.com/v1beta/interactions", body);
            var raw = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gemini call has failed with status {Status}", (int)response.StatusCode);
                return Ok(new { category = (string?)null });
            }
            var json = JsonNode.Parse(raw);
            string? category = null;
            foreach (var step in json!["steps"]!.AsArray())
            {
                if (step["type"]?.GetValue<string>() == "model_output")
                {
                    category = step["content"]![0]!["text"]!.GetValue<string>().Trim();
                    break;
                }
            }
            return Ok(new { category });
        }
    }

    public class SuggestRequest
    {
        public string Description { get; set; } = "";
        public List<string> Categories { get; set; } = new();
    }
}