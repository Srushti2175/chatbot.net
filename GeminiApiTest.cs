// This is a quick test file to verify Gemini API is working correctly
// Run this in a separate console app or comment it out after testing
/*

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

var apiKey = "AIzaSyCJnhtQtU55Co20erMKuVgIm0RlmCHqXC8";
var prompt = "Create a multiple-choice quiz about 'Python Basics' with 2 questions at a Beginner difficulty level. Format the response ONLY as a JSON array where each object has these fields: \"Question\" (string), \"Options\" (array of exactly 4 strings), and \"AnswerIndex\" (integer 0-3 indicating the correct option index). Do not include markdown blocks or any other text.";

var history = new List<(string role, string message)>();
var contents = new List<object>();

// Add current user message
contents.Add(new
{
    role = "user",
    parts = new[] { new { text = prompt } }
});

var requestBody = new
{
    systemInstruction = new
    {
        parts = new[]
        {
            new
            {
                text = @"You are an AI Study Assistant designed exclusively to help students with academic and educational topics.
Your rules:
1. ONLY answer questions related to studying, academics, education, or any field of knowledge.
2. Always be encouraging, supportive, and helpful to students.
3. Provide clear, well-structured answers with examples when useful."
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

using var client = new HttpClient();
client.Timeout = TimeSpan.FromSeconds(60);

var json = JsonConvert.SerializeObject(requestBody);
var content = new StringContent(json, Encoding.UTF8, "application/json");

var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

Console.WriteLine($"Testing Gemini API...");
Console.WriteLine($"URL: {url}");

var response = await client.PostAsync(url, content);
var responseBody = await response.Content.ReadAsStringAsync();

Console.WriteLine($"Status: {response.StatusCode}");
Console.WriteLine($"Response: {responseBody}");

if (response.IsSuccessStatusCode)
{
    var obj = JObject.Parse(responseBody);
    var text = obj["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
    Console.WriteLine($"Extracted Text: {text}");

    // Try to parse as JSON
    try
    {
        var quiz = JsonConvert.DeserializeObject(text);
        Console.WriteLine("Quiz parsed successfully!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to parse as JSON: {ex.Message}");
    }
}

*/
