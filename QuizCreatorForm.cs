using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Final_project.Models;
using Final_project.Services;
using System.Collections.Generic;

namespace Final_project
{
    public class QuizCreatorForm : Form
    {
        private readonly User _currentUser;
        private readonly GeminiService _geminiService;
        private readonly DatabaseHelper _dbHelper;

        private TextBox txtSubject;
        private Button btnGenerate;
        private Label lblStatus;

        public QuizCreatorForm(User user, string apiKey)
        {
            _currentUser = user;
            _geminiService = new GeminiService(apiKey);
            _dbHelper = new DatabaseHelper();

            this.ClientSize = new System.Drawing.Size(480, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Generate Quiz";

            Label lblTitle = new Label();
            lblTitle.Text = "Generate a 10-question multiple-choice quiz (uses Gemini)";
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(420, 25);
            this.Controls.Add(lblTitle);

            Label lblSubject = new Label();
            lblSubject.Text = "Subject / Topic:";
            lblSubject.Location = new Point(20, 60);
            lblSubject.Size = new Size(100, 25);
            this.Controls.Add(lblSubject);

            txtSubject = new TextBox();
            txtSubject.Location = new Point(130, 60);
            txtSubject.Size = new Size(320, 25);
            this.Controls.Add(txtSubject);

            btnGenerate = new Button();
            btnGenerate.Text = "Generate Quiz";
            btnGenerate.Location = new Point(130, 100);
            btnGenerate.Size = new Size(150, 35);
            btnGenerate.BackColor = Color.FromArgb(74, 122, 246);
            btnGenerate.ForeColor = Color.White;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += BtnGenerate_Click;
            this.Controls.Add(btnGenerate);

            lblStatus = new Label();
            lblStatus.Location = new Point(20, 150);
            lblStatus.Size = new Size(440, 40);
            lblStatus.ForeColor = Color.Gray;
            this.Controls.Add(lblStatus);
        }

        private async void BtnGenerate_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text?.Trim();
            if (string.IsNullOrWhiteSpace(subject))
            {
                MessageBox.Show("Please enter a subject or topic to generate a quiz.", "Missing Subject", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGenerate.Enabled = false;
            lblStatus.Text = "Requesting Gemini to create the quiz...";

            try
            {
                string prompt = BuildQuizPrompt(subject);
                string response = await _geminiService.GetResponseAsync(prompt, new List<(string, string)>());

                // Expecting the assistant to wrap quiz JSON with marker [[QUIZ_JSON: {...}]] so existing parser can pick it
                // If not, attempt to find JSON in response
                string quizJson = ExtractQuizJson(response);
                if (string.IsNullOrEmpty(quizJson))
                {
                    // Try to wrap whole response as a simple quiz
                    lblStatus.Text = "Gemini did not return quiz JSON. Please try again or refine the subject.";
                    btnGenerate.Enabled = true;
                    return;
                }

                var quiz = new Quiz
                {
                    UserId = _currentUser.Id,
                    Title = subject + " Quiz",
                    QuestionsJson = quizJson,
                    Status = "Pending",
                    CreatedAt = DateTime.Now
                };

                bool inserted = _dbHelper.InsertQuiz(quiz);
                if (inserted)
                {
                    lblStatus.Text = "Quiz generated and saved. Open Quizzes to take it.";
                    MessageBox.Show("Quiz created successfully! Open the Quizzes dashboard to take it.", "Quiz Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblStatus.Text = "Failed to save quiz to database.";
                    btnGenerate.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
                btnGenerate.Enabled = true;
            }
        }

        private string BuildQuizPrompt(string subject)
        {
            // Instruct Gemini to return a specific JSON structure so the app can parse it.
            return $@"Please generate a 10-question multiple-choice quiz on the subject: '{subject}'.
Return ONLY a JSON object wrapped inside the marker [[QUIZ_JSON: ... ]]. The JSON must have this structure:
title (string), questions (array with q, options array, answer fields).
Each question should have exactly 4 options labeled A, B, C, D.
The answer field should contain just the letter (A, B, C, or D).
Make sure to wrap the entire JSON object with [[QUIZ_JSON: and ]]";
        }

        private string ExtractQuizJson(string response)
        {
            if (string.IsNullOrEmpty(response)) return null;

            // Try to match the [[QUIZ_JSON: ... ]] marker
            string pattern = "\\[\\[QUIZ_JSON:\\s*(.*?)\\s*\\]\\]";
            var m = System.Text.RegularExpressions.Regex.Match(response, pattern, System.Text.RegularExpressions.RegexOptions.Singleline);
            string jsonCandidate = m.Success ? m.Groups[1].Value : response;

            // Clean up any markdown code block wrapper if present (e.g. ```json ... ```)
            if (jsonCandidate.Contains("```"))
            {
                var cleanMatch = System.Text.RegularExpressions.Regex.Match(jsonCandidate, @"```(?:json)?\s*(\{.*?\})\s*```", System.Text.RegularExpressions.RegexOptions.Singleline);
                if (cleanMatch.Success)
                {
                    return cleanMatch.Groups[1].Value;
                }
            }

            // Find the outer-most JSON object { ... }
            int start = jsonCandidate.IndexOf('{');
            int end = jsonCandidate.LastIndexOf('}');
            if (start >= 0 && end > start)
            {
                return jsonCandidate.Substring(start, end - start + 1);
            }

            return null;
        }
    }
}
