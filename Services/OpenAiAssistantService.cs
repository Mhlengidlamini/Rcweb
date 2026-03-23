using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Hosting;

namespace rc_tutors.Services
{
    public class OpenAiAssistantService
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration configuration;
        private readonly IHostEnvironment environment;

        public OpenAiAssistantService(HttpClient httpClient, IConfiguration configuration, IHostEnvironment environment)
        {
            this.httpClient = httpClient;
            this.configuration = configuration;
            this.environment = environment;
        }

        public async Task<string> GetReplyAsync(string userMessage, string portalRole, string userId)
        {
            var apiKey = configuration["OpenAI:ApiKey"] ?? Environment.GetEnvironmentVariable("OpenAI__ApiKey");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                if (environment.IsDevelopment())
                {
                    return "OpenAI API key is missing on the server. Set env var `OpenAI__ApiKey` (or appsettings `OpenAI:ApiKey`) and restart the backend.";
                }

                return "AI is currently not configured. Please contact the administrator.";
            }

            var model = configuration["OpenAI:Model"] ?? "gpt-4.1-mini";

            var systemPrompt = portalRole switch
            {
                "admin" => "You are the RC Tutors Admin Copilot. Help admins manage users and sessions. Be accurate, concise, and professional. If something requires restricted access, tell the admin what to do next.",
                _ => "You are the RC Tutors Student Assistant. Help students with tutoring sessions: explain concepts, suggest study plans, and help create clear session topics. Be accurate, concise, and professional. If the user asks for admin-only actions, redirect them appropriately."
            };

            // Keep the payload intentionally simple to avoid schema mismatches.
            // We embed the role/system guidance into the input text so we don't rely on optional parameters.
            var payload = new
            {
                model,
                max_output_tokens = 500,
                temperature = 0.4,
                input = $"{systemPrompt}\n\nUser: {userMessage}"
            };

            var requestJson = JsonSerializer.Serialize(payload);
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(requestJson, Encoding.UTF8, "application/json");

            using var response = await httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                if (environment.IsDevelopment())
                {
                    try
                    {
                        using var errorDoc = JsonDocument.Parse(responseBody);
                        if (errorDoc.RootElement.TryGetProperty("error", out var error) &&
                            error.ValueKind == JsonValueKind.Object &&
                            error.TryGetProperty("message", out var message) &&
                            message.ValueKind == JsonValueKind.String)
                        {
                            var details = message.GetString();
                            return $"AI error: {details}";
                        }
                    }
                    catch
                    {
                        // ignore parsing failures; fall back to raw body snippet below
                    }

                    var snippet = responseBody.Length > 300 ? responseBody.Substring(0, 300) : responseBody;
                    return $"AI error (raw): {snippet}";
                }

                // Avoid leaking sensitive info; log server-side in future if needed.
                return "AI is currently unavailable. Please try again.";
            }

            using var doc = JsonDocument.Parse(responseBody);
            var extracted = FindFirstOutputText(doc.RootElement);
            if (!string.IsNullOrWhiteSpace(extracted))
                return extracted;

            return "I couldn't generate a response. Please try again.";
        }

        private static string? FindFirstOutputText(JsonElement element)
        {
            // Recursively scan the Responses API payload for the first { type: "output_text", text: "..." } object.
            if (element.ValueKind == JsonValueKind.Object)
            {
                if (element.TryGetProperty("type", out var typeEl) &&
                    typeEl.ValueKind == JsonValueKind.String &&
                    string.Equals(typeEl.GetString(), "output_text", StringComparison.OrdinalIgnoreCase) &&
                    element.TryGetProperty("text", out var textEl) &&
                    textEl.ValueKind == JsonValueKind.String)
                {
                    return textEl.GetString();
                }

                foreach (var prop in element.EnumerateObject())
                {
                    var found = FindFirstOutputText(prop.Value);
                    if (!string.IsNullOrWhiteSpace(found)) return found;
                }
            }
            else if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    var found = FindFirstOutputText(item);
                    if (!string.IsNullOrWhiteSpace(found)) return found;
                }
            }

            return null;
        }
    }
}

