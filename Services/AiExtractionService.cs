using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using PdfExtractor.API.DTOs;

namespace PdfExtractor.API.Services
{
    /// <summary>
    /// AI Extraction Service that calls OpenAI GPT API to extract structured data from PDF text.
    /// Falls back to a smart regex-based extractor if no API key is configured.
    /// To use OpenAI: set "AiSettings:OpenAiApiKey" in appsettings.json.
    /// </summary>
    public class AiExtractionService : IAiExtractionService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<AiExtractionService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public AiExtractionService(
            IConfiguration config,
            ILogger<AiExtractionService> logger,
            IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ExtractedDataDto> ExtractStructuredDataAsync(string pdfText)
        {
            var apiKey = _config["AiSettings:OpenAiApiKey"];

            if (!string.IsNullOrWhiteSpace(apiKey) && apiKey != "YOUR_OPENAI_API_KEY_HERE")
            {
                _logger.LogInformation("Using OpenAI GPT for data extraction.");
                return await ExtractWithOpenAiAsync(pdfText, apiKey);
            }

            _logger.LogWarning("No OpenAI API key configured. Using smart regex extractor.");
            return ExtractWithRegex(pdfText);
        }

        private async Task<ExtractedDataDto> ExtractWithOpenAiAsync(string pdfText, string apiKey)
        {
            var prompt = $@"You are a data extraction assistant. Analyze the following resume/document text and extract structured information.
Return ONLY a valid JSON object with these exact fields (use empty string if not found):
{{
  ""name"": ""Full name of the person"",
  ""email"": ""Email address"",
  ""phone"": ""Phone number"",
  ""experience"": ""Years or description of experience""
}}

Document text:
{pdfText.Substring(0, Math.Min(pdfText.Length, 4000))}";

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "user", content = prompt }
                },
                temperature = 0.1,
                max_tokens = 500
            };

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("OpenAI API error: {StatusCode} - {Body}", response.StatusCode, responseBody);
                return ExtractWithRegex(pdfText);
            }

            using var doc = JsonDocument.Parse(responseBody);
            var messageContent = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "{}";

            // Extract JSON from possible markdown code block
            var jsonMatch = Regex.Match(messageContent, @"\{[\s\S]*\}");
            var extractedJson = jsonMatch.Success ? jsonMatch.Value : messageContent;

            var result = JsonSerializer.Deserialize<Dictionary<string, string>>(extractedJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new Dictionary<string, string>();

            return new ExtractedDataDto
            {
                Name = result.GetValueOrDefault("name", ""),
                Email = result.GetValueOrDefault("email", ""),
                Phone = result.GetValueOrDefault("phone", ""),
                Experience = result.GetValueOrDefault("experience", ""),
                RawAiResponse = messageContent
            };
        }

        private ExtractedDataDto ExtractWithRegex(string text)
        {
            _logger.LogInformation("Extracting data using smart regex patterns.");

            var dto = new ExtractedDataDto();

            // Email
            var emailMatch = Regex.Match(text,
                @"\b[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}\b");
            dto.Email = emailMatch.Success ? emailMatch.Value : "";

            // Phone (various formats)
            var phoneMatch = Regex.Match(text,
                @"(\+?\d{1,3}[\s\-]?)?(\(?\d{2,4}\)?[\s\-]?)(\d{3,4}[\s\-]?\d{3,4})");
            dto.Phone = phoneMatch.Success ? phoneMatch.Value.Trim() : "";

            // Experience (looks for patterns like "2 years", "3+ years experience", etc.)
            var expMatch = Regex.Match(text,
                @"(\d+\+?\s*(?:year|yr)s?\s*(?:of\s*)?(?:experience|exp)?)",
                RegexOptions.IgnoreCase);
            dto.Experience = expMatch.Success ? expMatch.Value.Trim() : "";

            // Name heuristic: first line with 2-4 capitalized words (common resume format)
            var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                            .Select(l => l.Trim())
                            .Where(l => l.Length > 0)
                            .ToList();

            foreach (var line in lines.Take(10))
            {
                var nameMatch = Regex.Match(line, @"^([A-Z][a-z]+(?:\s+[A-Z][a-z]+){1,3})$");
                if (nameMatch.Success)
                {
                    dto.Name = nameMatch.Value;
                    break;
                }
            }

            var mockJson = $@"{{""name"":""{dto.Name}"",""email"":""{dto.Email}"",""phone"":""{dto.Phone}"",""experience"":""{dto.Experience}""}}";
            dto.RawAiResponse = mockJson;

            return dto;
        }
    }
}
