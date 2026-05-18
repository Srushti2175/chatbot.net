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

        public async Task<string> GetResponseAsync(string userMessage, List<(string role, string message)> conversationHistory, string userPreferences = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_apiKey))
                    return "Error: Gemini API key is not configured.";

                using (var client = new HttpClient())
                {
                    var json = BuildJsonRequest(userMessage, conversationHistory, userPreferences);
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

        private string BuildJsonRequest(string userMessage, List<(string role, string message)> history, string preferences = null)
        {
            var sb = new StringBuilder();
            sb.Append("{");

            if (!string.IsNullOrWhiteSpace(preferences))
            {
                sb.Append("\"systemInstruction\": {\"parts\": [{\"text\": \"You are an AI study assistant. The user's personalized preferences are:\\n");
                sb.Append(EscapeJson(preferences));
                sb.Append("\\nPlease follow these preferences when generating responses.\\n\\nCRITICAL INSTRUCTION: If the user explicitly asks you to create or generate a quiz, test, or practice questions, you MUST generate a quiz and output it as a JSON block wrapped EXACTLY like this at the very end of your response:\\n[[QUIZ_JSON: {\\\"title\\\": \\\"Quiz Topic\\\", \\\"questions\\\": [{\\\"q\\\": \\\"Question 1?\\\", \\\"options\\\": [\\\"A\\\", \\\"B\\\", \\\"C\\\", \\\"D\\\"], \\\"answer\\\": \\\"A\\\"}]} ]]\"}]},");
            }
            else
            {
                sb.Append("\"systemInstruction\": {\"parts\": [{\"text\": \"You are an AI study assistant.\\n\\nCRITICAL INSTRUCTION: If the user explicitly asks you to create or generate a quiz, test, or practice questions, you MUST generate a quiz and output it as a JSON block wrapped EXACTLY like this at the very end of your response:\\n[[QUIZ_JSON: {\\\"title\\\": \\\"Quiz Topic\\\", \\\"questions\\\": [{\\\"q\\\": \\\"Question 1?\\\", \\\"options\\\": [\\\"A\\\", \\\"B\\\", \\\"C\\\", \\\"D\\\"], \\\"answer\\\": \\\"A\\\"}]} ]]\"}]},");
            }

            sb.Append("\"contents\": [");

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
                // Simple JSON parsing to extract the text response
                // Looking for: "text": "response content"
                int textIndex = json.IndexOf("\"text\":");
                if (textIndex == -1)
                    return null;

                int startIndex = json.IndexOf("\"", textIndex + 8);
                if (startIndex == -1)
                    return null;

                int endIndex = json.IndexOf("\"", startIndex + 1);
                if (endIndex == -1)
                    return null;

                string result = json.Substring(startIndex + 1, endIndex - startIndex - 1);

                // Unescape JSON strings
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
