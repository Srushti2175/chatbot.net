using Microsoft.AspNetCore.Mvc;
using Final_project.Models;
using Final_project.Services;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Final_project.Controllers
{
    public class QuizController : Controller
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly GeminiService _geminiService;

        public QuizController(IConfiguration configuration)
        {
            _dbHelper = new DatabaseHelper();
            var apiKey = configuration["GeminiApiKey"] ?? "YOUR_API_KEY";
            _geminiService = new GeminiService(apiKey);
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            var attempts = _dbHelper.GetQuizAttemptsByUser(userId.Value);
            return View(attempts);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string topic, string difficulty, int numQuestions)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            string prompt = $"Create a multiple-choice quiz about '{topic}' with {numQuestions} questions at a {difficulty} difficulty level. " +
                            $"Format the response ONLY as a JSON array where each object has these fields: " +
                            $"\"Question\" (string), \"Options\" (array of exactly 4 strings), and \"AnswerIndex\" (integer 0-3 indicating the correct option index). " +
                            $"Do not include markdown blocks or any other text.";

            try
            {
                var history = new List<(string, string)>();
                var aiResponse = await _geminiService.GetResponseAsync(prompt, history);

                // Check if the response is an error message
                if (aiResponse.StartsWith("Error"))
                {
                    System.Diagnostics.Debug.WriteLine($"QuizController: API returned error: {aiResponse}");
                    ViewBag.Error = aiResponse;
                    return View();
                }

                // Clean up response
                aiResponse = aiResponse.Replace("```json", "").Replace("```", "").Trim();

                System.Diagnostics.Debug.WriteLine($"QuizController: Cleaned Response: {aiResponse}");

                // Try to validate JSON before storing
                try
                {
                    var questions = JsonConvert.DeserializeObject<List<QuestionData>>(aiResponse);
                    if (questions == null || questions.Count == 0)
                    {
                        ViewBag.Error = "Quiz generation returned no questions. Please try again.";
                        return View();
                    }

                    System.Diagnostics.Debug.WriteLine($"QuizController: Successfully parsed {questions.Count} questions");
                }
                catch (JsonException jsonEx)
                {
                    System.Diagnostics.Debug.WriteLine($"QuizController: JSON Parse Error: {jsonEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"QuizController: Response was: {aiResponse}");
                    ViewBag.Error = $"Failed to parse quiz questions. Response was: {aiResponse.Substring(0, Math.Min(200, aiResponse.Length))}...";
                    return View();
                }

                HttpContext.Session.SetString("CurrentQuizJson", aiResponse);
                HttpContext.Session.SetString("CurrentQuizTopic", topic);

                return RedirectToAction("Take");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"QuizController: Exception: {ex}");
                ViewBag.Error = "Failed to generate quiz: " + ex.Message;
                return View();
            }
        }

        [HttpGet]
        public IActionResult Take()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToAction("Login", "Account");

            var json = HttpContext.Session.GetString("CurrentQuizJson");
            if (string.IsNullOrEmpty(json)) return RedirectToAction("Index");

            var quiz = new Quiz
            {
                Title = HttpContext.Session.GetString("CurrentQuizTopic") + " Quiz",
                QuestionsJson = json
            };

            return View(quiz);
        }

        [HttpPost]
        public IActionResult Submit(IFormCollection form)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return Unauthorized();

            var json = HttpContext.Session.GetString("CurrentQuizJson");
            var topic = HttpContext.Session.GetString("CurrentQuizTopic");
            if (string.IsNullOrEmpty(json)) return RedirectToAction("Index");

            int correctAnswers = 0;
            int totalQuestions = 0;

            try 
            {
                var questions = JsonConvert.DeserializeObject<List<QuestionData>>(json);
                totalQuestions = questions.Count;
                System.Diagnostics.Debug.WriteLine($"QuizController.Submit: Evaluating {totalQuestions} questions");

                for (int i = 0; i < totalQuestions; i++)
                {
                    string answerKey = $"q_{i}";
                    if (form.TryGetValue(answerKey, out var userAnsStr) && int.TryParse(userAnsStr, out int userAns))
                    {
                        bool isCorrect = userAns == questions[i].AnswerIndex;
                        System.Diagnostics.Debug.WriteLine($"QuizController.Submit: Q{i} - User Answer: {userAns}, Correct Answer: {questions[i].AnswerIndex}, Is Correct: {isCorrect}");
                        if (isCorrect)
                            correctAnswers++;
                    }
                }

                decimal scorePerc = totalQuestions > 0 ? ((decimal)correctAnswers / totalQuestions) * 100 : 0;
                System.Diagnostics.Debug.WriteLine($"QuizController.Submit: Final Score: {correctAnswers}/{totalQuestions} = {scorePerc}%");

                var attempt = new QuizAttempt
                {
                    UserId = userId.Value,
                    SessionId = Guid.NewGuid().ToString(),
                    Topic = topic,
                    TotalQ = totalQuestions,
                    Correct = correctAnswers,
                    Score = scorePerc,
                    TakenAt = DateTime.Now
                };

                _dbHelper.InsertQuizAttempt(attempt);

                HttpContext.Session.Remove("CurrentQuizJson");
                HttpContext.Session.Remove("CurrentQuizTopic");

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"QuizController.Submit: Exception - {ex}");
                return BadRequest("Error parsing quiz: " + ex.Message);
            }
        }

        private class QuestionData
        {
            public string Question { get; set; }
            public List<string> Options { get; set; }
            public int AnswerIndex { get; set; }
        }
    }
}
