using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Services
{
    public class GeminiService
    {
        private readonly string _apiKey;
        private const string API_BASE_URL = "https://generativelanguage.googleapis.com/v1/models/gemini-2.5-flash:generateContent";

        public GeminiService(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> GetResponseAsync(string userMessage, List<(string role, string message)> conversationHistory)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_apiKey))
                    return "Error: Gemini API key is not configured.";

                using (var client = new HttpClient())
                {
                    var json = BuildJsonRequest(userMessage, conversationHistory);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var url = $"{API_BASE_URL}?key={_apiKey}";
                    var response = await client.PostAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        return $"Error from Gemini API: {response.StatusCode} - {errorContent}";
                    }

                    var responseJson = await response.Content.ReadAsStringAsync();
                    var result = ParseJsonResponse(responseJson);

                    if (!string.IsNullOrEmpty(result))
                        return result;

                    return "No response from Gemini.";
                }
            }
            catch (Exception ex)
            {
                return $"Error calling Gemini API: {ex.Message}";
            }
        }

        private string BuildJsonRequest(string userMessage, List<(string role, string message)> history)
        {
            var sb = new StringBuilder();
            sb.Append("{\"contents\": [");

            // Add conversation history
            bool first = true;
            foreach (var (role, message) in history)
            {
                if (!first) sb.Append(",");
                sb.Append("{\"role\": \"");
                sb.Append(role == "user" ? "user" : "model");
                sb.Append("\", \"parts\": [{\"text\": \"");
                sb.Append(EscapeJson(message));
                sb.Append("\"}]}");
                first = false;
            }

            // Add current message
            if (!first) sb.Append(",");
            sb.Append("{\"role\": \"user\", \"parts\": [{\"text\": \"");
            sb.Append(EscapeJson(userMessage));
            sb.Append("\"}]}");

            sb.Append("], \"generationConfig\": {\"temperature\": 0.9, \"topK\": 1, \"topP\": 1.0, \"maxOutputTokens\": 2048}}");

            return sb.ToString();
        }

        private string EscapeJson(string text)
        {
            return text
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }

        private string ParseJsonResponse(string json)
        {
            try
            {
                // Find the "text" property index
                int textPropIndex = json.IndexOf("\"text\"");
                if (textPropIndex == -1)
                    return null;

                // Find the colon after "text"
                int colonIndex = json.IndexOf(":", textPropIndex);
                if (colonIndex == -1)
                    return null;

                // Find the opening quote of the string value
                int startQuoteIndex = json.IndexOf("\"", colonIndex);
                if (startQuoteIndex == -1)
                    return null;

                int valueStart = startQuoteIndex + 1;
                int valueEnd = -1;
                bool isEscaped = false;

                // Scan character-by-character to find the true closing quote (ignoring escaped quotes)
                for (int i = valueStart; i < json.Length; i++)
                {
                    char c = json[i];
                    if (isEscaped)
                    {
                        isEscaped = false;
                    }
                    else if (c == '\\')
                    {
                        isEscaped = true;
                    }
                    else if (c == '"')
                    {
                        valueEnd = i;
                        break;
                    }
                }

                if (valueEnd == -1)
                    return null;

                string result = json.Substring(valueStart, valueEnd - valueStart);

                // Unescape JSON strings correctly
                result = result
                    .Replace("\\n", "\n")
                    .Replace("\\r", "\r")
                    .Replace("\\t", "\t")
                    .Replace("\\\"", "\"")
                    .Replace("\\\\", "\\");

                return result;
            }
            catch
            {
                return null;
            }
        }
    }
}
