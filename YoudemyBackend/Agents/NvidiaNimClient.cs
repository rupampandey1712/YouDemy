using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace YoudemyBackend.Agents
{
    public class NvidiaNimClient
    {
        private const string DefaultBaseUrl = "https://integrate.api.nvidia.com/v1";
        private const string DefaultModel = "moonshotai/kimi-k2.6";

        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public NvidiaNimClient(HttpClient http, IConfiguration configuration)
        {
            _http = http;
            _configuration = configuration;
        }

        public async Task<string> GenerateAsync(string systemInstruction, string prompt, CancellationToken cancellationToken = default)
        {
            var apiKey = _configuration["Nvidia:ApiKey"]
                ?? _configuration["NVIDIA_API_KEY"]
                ?? Environment.GetEnvironmentVariable("NVIDIA_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return "NVIDIA NIM is not configured. Set Nvidia__ApiKey or NVIDIA_API_KEY in environment variables or user secrets to enable this agent.";
            }

            var baseUrl = (_configuration["Nvidia:BaseUrl"] ?? DefaultBaseUrl).TrimEnd('/');
            var model = _configuration["Nvidia:Model"] ?? DefaultModel;
            var maxCompletionTokens = GetConfiguredInt("Nvidia:MaxCompletionTokens", 16384);
            var temperature = GetConfiguredDouble("Nvidia:Temperature", 1);
            var topP = GetConfiguredDouble("Nvidia:TopP", 1);

            var request = new
            {
                model,
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = $"{systemInstruction}\nReturn only valid JSON unless the user explicitly asks for another format."
                    },
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                },
                temperature,
                top_p = topP,
                max_completion_tokens = maxCompletionTokens,
                stream = false
            };

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/chat/completions")
            {
                Content = JsonContent.Create(request)
            };
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var response = await _http.SendAsync(httpRequest, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return JsonSerializer.Serialize(new { error = "NVIDIA NIM request failed", detail = body });
            }

            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
            {
                return "{}";
            }

            var message = choices[0].GetProperty("message");
            if (message.TryGetProperty("content", out var contentElement))
            {
                var content = contentElement.ValueKind == JsonValueKind.String
                    ? contentElement.GetString()
                    : contentElement.GetRawText();

                if (!string.IsNullOrWhiteSpace(content))
                {
                    return content;
                }
            }

            return "{}";
        }

        private int GetConfiguredInt(string key, int fallback)
        {
            return int.TryParse(_configuration[key], out var value) ? value : fallback;
        }

        private double GetConfiguredDouble(string key, double fallback)
        {
            return double.TryParse(_configuration[key], out var value) ? value : fallback;
        }
    }
}
