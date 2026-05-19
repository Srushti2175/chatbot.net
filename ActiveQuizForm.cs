using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using Final_project.Models;
using Final_project.Services;

namespace Final_project
{
    public class ActiveQuizForm : Form
    {
        private readonly Quiz _quiz;
        private readonly DatabaseHelper _dbHelper;
        private readonly GeminiService _geminiService;
        private List<QuizQuestion> _questions;
        private Dictionary<int, string> _userAnswers; // Store user answers for each question
        private int _currentIndex = 0;
        private string _selectedAnswer = "";
        private bool _loadFailed = false;

        // UI Controls
        private Label lblQuizTitle;
        private Label lblQuestionIndex;
        private ProgressBar progressBar;
        private Label lblQuestionText;
        private Panel panelOptions;
        private Button btnNext;

        public ActiveQuizForm(Quiz quiz)
        {
            _quiz = quiz;
            _dbHelper = new DatabaseHelper();

            // Initialize GeminiService with API key from config
            string apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
            _geminiService = new GeminiService(apiKey);

            _userAnswers = new Dictionary<int, string>();

            this.ClientSize = new System.Drawing.Size(800, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Taking Quiz: " + quiz.Title;

            _questions = ParseQuestions(quiz.QuestionsJson);

            if (_questions.Count == 0)
            {
                _loadFailed = true;
                return;
            }

            // White Quiz Card
            Panel card = new Panel();
            card.Size = new System.Drawing.Size(720, 470);
            card.Location = new System.Drawing.Point(40, 40);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            // Title
            lblQuizTitle = new Label();
            lblQuizTitle.Text = quiz.Title;
            lblQuizTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblQuizTitle.ForeColor = Color.FromArgb(41, 128, 185);
            lblQuizTitle.Location = new Point(30, 20);
            lblQuizTitle.Size = new Size(660, 30);
            card.Controls.Add(lblQuizTitle);

            // Progress Bar
            progressBar = new ProgressBar();
            progressBar.Location = new Point(30, 60);
            progressBar.Size = new Size(660, 10);
            progressBar.Maximum = _questions.Count;
            card.Controls.Add(progressBar);

            // Question Index
            lblQuestionIndex = new Label();
            lblQuestionIndex.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQuestionIndex.ForeColor = Color.Gray;
            lblQuestionIndex.Location = new Point(30, 85);
            lblQuestionIndex.Size = new Size(200, 20);
            card.Controls.Add(lblQuestionIndex);

            // Question Text
            lblQuestionText = new Label();
            lblQuestionText.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblQuestionText.ForeColor = Color.FromArgb(33, 37, 41);
            lblQuestionText.Location = new Point(30, 115);
            lblQuestionText.Size = new Size(660, 60);
            card.Controls.Add(lblQuestionText);

            // Options Panel
            panelOptions = new Panel();
            panelOptions.Location = new Point(30, 190);
            panelOptions.Size = new Size(660, 200);
            card.Controls.Add(panelOptions);

            // Next / Finish Button
            btnNext = new Button();
            btnNext.Location = new Point(540, 405);
            btnNext.Size = new Size(150, 45);
            btnNext.BackColor = Color.FromArgb(74, 122, 246);
            btnNext.ForeColor = Color.White;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNext.Click += BtnNext_Click;
            card.Controls.Add(btnNext);

            DisplayQuestion();
        }

        private void DisplayQuestion()
        {
            if (_currentIndex >= _questions.Count) return;

            var currentQuestion = _questions[_currentIndex];

            // Update Progress
            progressBar.Value = _currentIndex;
            lblQuestionIndex.Text = $"Question {_currentIndex + 1} of {_questions.Count}";
            lblQuestionText.Text = currentQuestion.QuestionText;

            // Clear previous options
            panelOptions.Controls.Clear();
            _selectedAnswer = "";

            int startY = 10;
            int gap = 45;

            for (int i = 0; i < currentQuestion.Options.Count; i++)
            {
                string opt = currentQuestion.Options[i];
                RadioButton rb = new RadioButton();
                rb.Text = opt;
                rb.Font = new Font("Segoe UI", 10F);
                rb.ForeColor = Color.FromArgb(50, 50, 50);
                rb.Location = new Point(10, startY + (i * gap));
                rb.Size = new Size(640, 30);
                
                // Add click listener
                rb.CheckedChanged += (s, e) =>
                {
                    if (rb.Checked)
                    {
                        // Clean answer parsing (some might output 'A' or the full text)
                        _selectedAnswer = opt;
                    }
                };

                panelOptions.Controls.Add(rb);
            }

            if (_currentIndex == _questions.Count - 1)
            {
                btnNext.Text = "Submit Quiz";
            }
            else
            {
                btnNext.Text = "Next Question";
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedAnswer))
            {
                MessageBox.Show("Please select an option before proceeding.", "Select Option", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Store the selected answer
            _userAnswers[_currentIndex] = _selectedAnswer;

            _currentIndex++;

            if (_currentIndex < _questions.Count)
            {
                DisplayQuestion();
            }
            else
            {
                // All questions answered, submit to Gemini for grading
                SubmitQuizForGrading();
            }
        }

        private async void SubmitQuizForGrading()
        {
            btnNext.Enabled = false;
            MessageBox.Show("Submitting your quiz for grading...", "Please Wait", MessageBoxButtons.OK, MessageBoxIcon.Information);

            try
            {
                string gradingPrompt = BuildGradingPrompt();
                string gradingResponse = await _geminiService.GetResponseAsync(gradingPrompt, new List<(string, string)>());

                // Parse score from Gemini response - it should return something like "Score: 8/10"
                int score = ParseScore(gradingResponse);
                string finalScore = $"{score}/{_questions.Count}";

                // Update quiz in database
                _dbHelper.UpdateQuizScore(_quiz.Id, finalScore);

                MessageBox.Show($"Congratulations! You completed the quiz!\n\nYour Score: {finalScore}\n\nGemini's Feedback:\n{gradingResponse}", 
                    "Quiz Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting quiz for grading: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnNext.Enabled = true;
            }
        }

        private string BuildGradingPrompt()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Please grade the following quiz answers. Return ONLY a JSON object in this format:");
            sb.AppendLine("{ \"score\": <number>, \"totalQuestions\": <number>, \"feedback\": \"detailed feedback\" }");
            sb.AppendLine();

            for (int i = 0; i < _questions.Count; i++)
            {
                var q = _questions[i];
                string userAnswer = _userAnswers.ContainsKey(i) ? _userAnswers[i] : "No answer";

                sb.AppendLine($"Question {i + 1}: {q.QuestionText}");
                sb.AppendLine($"Options: {string.Join(", ", q.Options)}");
                sb.AppendLine($"Correct Answer: {q.Answer}");
                sb.AppendLine($"User's Answer: {userAnswer}");
                sb.AppendLine();
            }

            sb.AppendLine("Based on the quiz above, grade the student and provide constructive feedback.");
            return sb.ToString();
        }

        private int ParseScore(string response)
        {
            // Try to extract score from JSON-like fields "score" or score
            var scoreMatch = System.Text.RegularExpressions.Regex.Match(response, @"""?score""?\s*:\s*(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (scoreMatch.Success && int.TryParse(scoreMatch.Groups[1].Value, out int score))
            {
                return Math.Min(score, _questions.Count); // Cap at total questions
            }

            // Try simple format like "Score: 7" or "Score is 7"
            var simpleMatch = System.Text.RegularExpressions.Regex.Match(response, @"Score\s*(?::|is)?\s*(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (simpleMatch.Success && int.TryParse(simpleMatch.Groups[1].Value, out int simpleScore))
            {
                return Math.Min(simpleScore, _questions.Count);
            }

            // Try a fraction like 7/10 or 7 / 10
            var slashMatch = System.Text.RegularExpressions.Regex.Match(response, @"(\d+)\s*/\s*\d+");
            if (slashMatch.Success && int.TryParse(slashMatch.Groups[1].Value, out int slashScore))
            {
                return Math.Min(slashScore, _questions.Count);
            }

            return 0; // Default if unable to parse
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_loadFailed)
            {
                MessageBox.Show("Could not load questions for this quiz. The quiz data might be invalid, empty, or corrupted.", "Quiz Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private List<QuizQuestion> ParseQuestions(string json)
        {
            var list = new List<QuizQuestion>();
            try
            {
                var response = Newtonsoft.Json.JsonConvert.DeserializeObject<GeminiQuizResponse>(json);
                if (response?.Questions != null)
                {
                    foreach (var gq in response.Questions)
                    {
                        string qText = !string.IsNullOrWhiteSpace(gq.Q) ? gq.Q : gq.Question;
                        string ans = !string.IsNullOrWhiteSpace(gq.Answer) ? gq.Answer : 
                                     (!string.IsNullOrWhiteSpace(gq.CorrectAnswer) ? gq.CorrectAnswer : gq.CorrectAnswer2);
                        
                        var q = new QuizQuestion 
                        { 
                            QuestionText = qText, 
                            Answer = ans 
                        };

                        var optionsList = gq.GetOptions();
                        if (optionsList != null)
                        {
                            foreach (var opt in optionsList)
                            {
                                if (!string.IsNullOrWhiteSpace(opt))
                                {
                                    q.Options.Add(opt);
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(q.QuestionText))
                        {
                            list.Add(q);
                        }
                    }
                }
            }
            catch
            {
                // Fallback to manual regex parsing if Newtonsoft.Json fails
                return ParseQuestionsFallback(json);
            }

            if (list.Count == 0)
            {
                // If Newtonsoft parsed successfully but returned 0 questions, try fallback
                return ParseQuestionsFallback(json);
            }

            return list;
        }

        private List<QuizQuestion> ParseQuestionsFallback(string json)
        {
            var list = new List<QuizQuestion>();
            try
            {
                int questionsStart = json.IndexOf("\"questions\"", StringComparison.OrdinalIgnoreCase);
                if (questionsStart == -1) questionsStart = json.IndexOf("questions", StringComparison.OrdinalIgnoreCase);
                if (questionsStart == -1) return list;

                int arrayStart = json.IndexOf("[", questionsStart);
                if (arrayStart == -1) return list;
                int arrayEnd = json.LastIndexOf("]");
                if (arrayEnd == -1) return list;

                string arrayContent = json.Substring(arrayStart + 1, arrayEnd - arrayStart - 1);
                
                var blocks = System.Text.RegularExpressions.Regex.Matches(arrayContent, @"\{.*?\}(?=\s*(,|\s*\]|\s*\}|$))", System.Text.RegularExpressions.RegexOptions.Singleline);
                
                foreach (System.Text.RegularExpressions.Match block in blocks)
                {
                    string blockText = block.Value;
                    
                    string qText = System.Text.RegularExpressions.Regex.Match(blockText, @"""q(?:uestion)?""\s*:\s*""(.*?)""", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Groups[1].Value;
                    string ans = System.Text.RegularExpressions.Regex.Match(blockText, @"""(?:correct_?[aA]nswer|ans|answer)""\s*:\s*""(.*?)""", System.Text.RegularExpressions.RegexOptions.IgnoreCase).Groups[1].Value;
                    
                    var q = new QuizQuestion { QuestionText = qText, Answer = ans };
                    
                    string optionsRaw = System.Text.RegularExpressions.Regex.Match(blockText, @"""options""\s*:\s*\[(.*?)\]", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
                    var optMatches = System.Text.RegularExpressions.Regex.Matches(optionsRaw, @"""(.*?)""");
                    foreach (System.Text.RegularExpressions.Match optMatch in optMatches)
                    {
                        q.Options.Add(optMatch.Groups[1].Value);
                    }
                    
                    if (!string.IsNullOrEmpty(q.QuestionText))
                    {
                        list.Add(q);
                    }
                }
            }
            catch { }
            return list;
        }
    }

    public class QuizQuestion
    {
        public string QuestionText { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public string Answer { get; set; }
    }

    public class GeminiQuizResponse
    {
        [Newtonsoft.Json.JsonProperty("title")]
        public string Title { get; set; }

        [Newtonsoft.Json.JsonProperty("questions")]
        public List<GeminiQuizQuestion> Questions { get; set; }
    }

    public class GeminiQuizQuestion
    {
        [Newtonsoft.Json.JsonProperty("q")]
        public string Q { get; set; }

        [Newtonsoft.Json.JsonProperty("question")]
        public string Question { get; set; }

        [Newtonsoft.Json.JsonProperty("options")]
        public Newtonsoft.Json.Linq.JToken OptionsToken { get; set; }

        [Newtonsoft.Json.JsonProperty("answer")]
        public string Answer { get; set; }

        [Newtonsoft.Json.JsonProperty("correctAnswer")]
        public string CorrectAnswer { get; set; }

        [Newtonsoft.Json.JsonProperty("correct_answer")]
        public string CorrectAnswer2 { get; set; }

        public List<string> GetOptions()
        {
            var list = new List<string>();
            if (OptionsToken == null) return list;

            if (OptionsToken is Newtonsoft.Json.Linq.JArray array)
            {
                foreach (var item in array)
                {
                    string s = item.ToString();
                    if (!string.IsNullOrWhiteSpace(s))
                    {
                        list.Add(s);
                    }
                }
            }
            else if (OptionsToken is Newtonsoft.Json.Linq.JObject obj)
            {
                foreach (var prop in obj.Properties())
                {
                    string key = prop.Name;
                    string val = prop.Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        if (val.StartsWith(key, StringComparison.OrdinalIgnoreCase))
                        {
                            list.Add(val);
                        }
                        else
                        {
                            list.Add($"{key}. {val}");
                        }
                    }
                }
            }
            return list;
        }
    }
}
