using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Final_project.Services
{
    public class GeminiService
    {
        private readonly string _apiKey;
        private const string API_BASE_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        public GeminiService(string apiKey)
        {
            _apiKey = apiKey;
        }

        public async Task<string> GetResponseAsync(string userMessage, List<(string role, string message)> conversationHistory)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(_apiKey) || _apiKey == "YOUR_API_KEY")
                    {
                        var errorMsg = "Error: Gemini API key is not configured. Please add your key to appsettings.Development.json.";
                        System.Diagnostics.Debug.WriteLine($"GeminiService Error: {errorMsg}");
                        return errorMsg;
                    }

                    using (var client = new HttpClient())
                    {
                        client.Timeout = TimeSpan.FromSeconds(60);

                        var requestBody = BuildRequest(userMessage, conversationHistory);
                        var json = JsonConvert.SerializeObject(requestBody);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var url = $"{API_BASE_URL}?key={_apiKey}";
                        System.Diagnostics.Debug.WriteLine($"GeminiService: Sending request to {url}");

                        var response = await client.PostAsync(url, content);
                        var responseBody = await response.Content.ReadAsStringAsync();

                        System.Diagnostics.Debug.WriteLine($"GeminiService: Response Status: {response.StatusCode}");
                        System.Diagnostics.Debug.WriteLine($"GeminiService: Response Body: {responseBody}");

                        if (!response.IsSuccessStatusCode)
                        {
                            var errorMsg = $"Error from Gemini API: {response.StatusCode} - {responseBody}";
                            System.Diagnostics.Debug.WriteLine($"GeminiService Error: {errorMsg}");
                            return errorMsg;
                        }

                        var result = ParseResponse(responseBody);
                        System.Diagnostics.Debug.WriteLine($"GeminiService: Parsed Response: {result}");
                        return result;
                    }
                }
                catch (TaskCanceledException)
                {
                    var errorMsg = "Error: Request to Gemini timed out. Please try again.";
                    System.Diagnostics.Debug.WriteLine($"GeminiService Error: {errorMsg}");
                    return errorMsg;
                }
                catch (Exception ex)
                {
                    var errorMsg = $"Error calling Gemini API: {ex.Message}";
                    System.Diagnostics.Debug.WriteLine($"GeminiService Error: {errorMsg}");
                    return errorMsg;
                }
            }

        private object BuildRequest(string userMessage, List<(string role, string message)> history)
        {
            var contents = new List<object>();

            // Add past conversation history for context
            foreach (var (role, msg) in history)
            {
                contents.Add(new
                {
                    role = role == "user" ? "user" : "model",
                    parts = new[] { new { text = msg } }
                });
            }

            // Add the current user message
            contents.Add(new
            {
                role = "user",
                parts = new[] { new { text = userMessage } }
            });

            return new
            {
                systemInstruction = new
                {
                    parts = new[]
                    {
                        new
                        {
                            text = @"You are an AI Study Assistant designed exclusively to help students with academic and educational topics.

Your rules:
1. ONLY answer questions related to studying, academics, education, or any field of knowledge (science, math, history, literature, programming, engineering, medicine, law, arts, economics, etc.).
2. If a student asks something NOT related to studying or academics (e.g. entertainment, gossip, personal advice, jokes, cooking, sports scores, etc.), you must politely decline with this message: 'I appreciate your interest! However, I am exclusively designed to assist with study and academic topics. Feel free to ask me anything related to your studies — I am here to help you learn!'
3. Always be encouraging, supportive, and helpful to students.
4. Provide clear, well-structured answers with examples when useful.
5. You may help with ANY academic subject or field of study from any level (school, college, university, professional)."
                        }
                    }
                },
                contents,
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = 2048
                }
            };
        }

        private string ParseResponse(string json)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"GeminiService.ParseResponse: Parsing response: {json.Substring(0, Math.Min(500, json.Length))}");

                var obj = JObject.Parse(json);

                // Try to get the text content from Gemini v1beta response structure
                var text = obj["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();

                if (string.IsNullOrEmpty(text))
                {
                    // Log the entire structure for debugging
                    System.Diagnostics.Debug.WriteLine($"GeminiService.ParseResponse: Could not extract text from response. Full JSON: {json}");
                    return "Error parsing Gemini response: No text content found in response structure.";
                }

                System.Diagnostics.Debug.WriteLine($"GeminiService.ParseResponse: Successfully extracted text: {text.Substring(0, Math.Min(300, text.Length))}");
                return text;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GeminiService.ParseResponse: Exception - {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"GeminiService.ParseResponse: JSON input was: {json}");
                return $"Error parsing Gemini response: {ex.Message}";
            }
        }
    }
}
