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
    public class QuizDashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly DatabaseHelper _dbHelper;
        private readonly GeminiService _geminiService;

        private FlowLayoutPanel panelPending;
        private FlowLayoutPanel panelCompleted;

        // UI Controls for generating quiz
        private TextBox txtSubjectName;
        private Button btnGenerateQuiz;
        private Label lblStatus;

        public QuizDashboardForm(User user)
        {
            _currentUser = user;
            _dbHelper = new DatabaseHelper();

            // Retrieve the API key dynamically from your App.config settings securely
            string apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
            _geminiService = new GeminiService(apiKey);

            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Your Study Quizzes";

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "🎯 Quiz Dashboard";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(41, 128, 185);
            lblTitle.Location = new Point(40, 20);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            // Back button
            Button btnBack = new Button();
            btnBack.Text = "Back to Chat";
            btnBack.Location = new Point(840, 20);
            btnBack.Size = new Size(120, 35);
            btnBack.BackColor = Color.FromArgb(74, 122, 246);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBack.Click += (s, e) => this.Close();
            this.Controls.Add(btnBack);

            // -------------------------------------------------------------
            // Quick Quiz Generator Panel (Directly inside Quiz Section)
            // -------------------------------------------------------------
            Panel generatorPanel = new Panel();
            generatorPanel.Location = new Point(40, 70);
            generatorPanel.Size = new Size(920, 85);
            generatorPanel.BackColor = Color.White;
            generatorPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(generatorPanel);

            Label lblGeneratorTitle = new Label();
            lblGeneratorTitle.Text = "⚡ Quick Quiz Generator";
            lblGeneratorTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGeneratorTitle.ForeColor = Color.FromArgb(41, 128, 185);
            lblGeneratorTitle.Location = new Point(15, 10);
            lblGeneratorTitle.AutoSize = true;
            generatorPanel.Controls.Add(lblGeneratorTitle);

            Label lblSubject = new Label();
            lblSubject.Text = "Subject / Topic:";
            lblSubject.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubject.ForeColor = Color.FromArgb(33, 37, 41);
            lblSubject.Location = new Point(15, 45);
            lblSubject.AutoSize = true;
            generatorPanel.Controls.Add(lblSubject);

            txtSubjectName = new TextBox();
            txtSubjectName.Location = new Point(120, 42);
            txtSubjectName.Size = new Size(420, 25);
            txtSubjectName.Font = new Font("Segoe UI", 10F);
            generatorPanel.Controls.Add(txtSubjectName);

            btnGenerateQuiz = new Button();
            btnGenerateQuiz.Text = "Generate 10-Question Quiz";
            btnGenerateQuiz.Location = new Point(560, 38);
            btnGenerateQuiz.Size = new Size(200, 30);
            btnGenerateQuiz.BackColor = Color.FromArgb(74, 122, 246);
            btnGenerateQuiz.ForeColor = Color.White;
            btnGenerateQuiz.FlatStyle = FlatStyle.Flat;
            btnGenerateQuiz.FlatAppearance.BorderSize = 0;
            btnGenerateQuiz.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGenerateQuiz.Click += BtnGenerateQuiz_Click;
            generatorPanel.Controls.Add(btnGenerateQuiz);

            lblStatus = new Label();
            lblStatus.Location = new Point(770, 43);
            lblStatus.Size = new Size(140, 20);
            lblStatus.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Text = "";
            generatorPanel.Controls.Add(lblStatus);

            // Left Section Panel (Not Given Quizzes)
            Panel leftPanel = new Panel();
            leftPanel.Location = new Point(40, 180);
            leftPanel.Size = new Size(440, 480);
            leftPanel.BackColor = Color.White;
            leftPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(leftPanel);

            Label lblPending = new Label();
            lblPending.Text = "📝 Pending Quizzes";
            lblPending.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPending.ForeColor = Color.FromArgb(33, 37, 41);
            lblPending.Location = new Point(20, 20);
            lblPending.AutoSize = true;
            leftPanel.Controls.Add(lblPending);

            panelPending = new FlowLayoutPanel();
            panelPending.Location = new Point(20, 60);
            panelPending.Size = new Size(400, 400);
            panelPending.AutoScroll = true;
            leftPanel.Controls.Add(panelPending);

            // Right Section Panel (Completed Quizzes)
            Panel rightPanel = new Panel();
            rightPanel.Location = new Point(520, 180);
            rightPanel.Size = new Size(440, 480);
            rightPanel.BackColor = Color.White;
            rightPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(rightPanel);

            Label lblCompleted = new Label();
            lblCompleted.Text = "🏆 Quiz History & Scores";
            lblCompleted.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCompleted.ForeColor = Color.FromArgb(33, 37, 41);
            lblCompleted.Location = new Point(20, 20);
            lblCompleted.AutoSize = true;
            rightPanel.Controls.Add(lblCompleted);

            panelCompleted = new FlowLayoutPanel();
            panelCompleted.Location = new Point(20, 60);
            panelCompleted.Size = new Size(400, 400);
            panelCompleted.AutoScroll = true;
            rightPanel.Controls.Add(panelCompleted);

            LoadQuizzes();
        }

        private async void BtnGenerateQuiz_Click(object sender, EventArgs e)
        {
            string subject = txtSubjectName.Text?.Trim();
            if (string.IsNullOrWhiteSpace(subject))
            {
                MessageBox.Show("Please enter a subject or topic to generate a quiz.", "Missing Subject", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGenerateQuiz.Enabled = false;
            lblStatus.Text = "Generating...";
            lblStatus.ForeColor = Color.FromArgb(41, 128, 185);

            try
            {
                string prompt = BuildQuizPrompt(subject);
                string response = await _geminiService.GetResponseAsync(prompt, new List<(string, string)>());

                string quizJson = ExtractQuizJson(response);
                if (string.IsNullOrEmpty(quizJson))
                {
                    lblStatus.Text = "Failed JSON extraction.";
                    lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
                    MessageBox.Show("Gemini did not return a valid quiz JSON. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnGenerateQuiz.Enabled = true;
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
                    lblStatus.Text = "Success!";
                    lblStatus.ForeColor = Color.FromArgb(46, 204, 113);
                    txtSubjectName.Clear();
                    LoadQuizzes(); // Refresh list to reflect the new quiz
                    MessageBox.Show("Quiz created successfully! Click 'Take Quiz' on the left to start.", "Quiz Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = "Failed to save.";
                    lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
                    MessageBox.Show("Failed to save quiz to database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error.";
                lblStatus.ForeColor = Color.FromArgb(231, 76, 60);
                MessageBox.Show("Error generating quiz: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerateQuiz.Enabled = true;
            }
        }

        private string BuildQuizPrompt(string subject)
        {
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

        private void LoadQuizzes()
        {
            panelPending.Controls.Clear();
            panelCompleted.Controls.Clear();

            try
            {
                List<Quiz> quizzes = _dbHelper.GetQuizzesByUser(_currentUser.Id);

                foreach (var quiz in quizzes)
                {
                    if (quiz.Status == "Pending")
                    {
                        panelPending.Controls.Add(CreateQuizCard(quiz, false));
                    }
                    else
                    {
                        panelCompleted.Controls.Add(CreateQuizCard(quiz, true));
                    }
                }

                if (panelPending.Controls.Count == 0)
                {
                    Label lblEmpty = new Label();
                    lblEmpty.Text = "No pending quizzes! Enter a subject above to generate one.";
                    lblEmpty.ForeColor = Color.Gray;
                    lblEmpty.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                    lblEmpty.AutoSize = true;
                    panelPending.Controls.Add(lblEmpty);
                }

                if (panelCompleted.Controls.Count == 0)
                {
                    Label lblEmpty = new Label();
                    lblEmpty.Text = "No completed quizzes yet. Complete your first test!";
                    lblEmpty.ForeColor = Color.Gray;
                    lblEmpty.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
                    lblEmpty.AutoSize = true;
                    panelCompleted.Controls.Add(lblEmpty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading quizzes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateQuizCard(Quiz quiz, bool isCompleted)
        {
            Panel card = new Panel();
            card.Size = new Size(375, 80);
            card.BackColor = Color.FromArgb(248, 249, 250);
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(0, 0, 0, 10);

            Label lblTitle = new Label();
            lblTitle.Text = quiz.Title;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitle.Location = new Point(15, 15);
            lblTitle.Size = new Size(220, 20);
            card.Controls.Add(lblTitle);

            Label lblDate = new Label();
            lblDate.Text = "Created: " + quiz.CreatedAt.ToString("MM/dd/yyyy");
            lblDate.Font = new Font("Segoe UI", 8F);
            lblDate.ForeColor = Color.Gray;
            lblDate.Location = new Point(15, 40);
            lblDate.Size = new Size(220, 20);
            card.Controls.Add(lblDate);

            if (isCompleted)
            {
                // Score Badge
                Label lblScore = new Label();
                lblScore.Text = "Score: " + quiz.Score;
                lblScore.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblScore.ForeColor = Color.White;
                lblScore.BackColor = Color.FromArgb(46, 204, 113); // Green
                lblScore.TextAlign = ContentAlignment.MiddleCenter;
                lblScore.Location = new Point(255, 20);
                lblScore.Size = new Size(100, 35);
                
                // Rounded visual
                card.Controls.Add(lblScore);
            }
            else
            {
                // Play Button
                Button btnPlay = new Button();
                btnPlay.Text = "Take Quiz";
                btnPlay.Location = new Point(255, 20);
                btnPlay.Size = new Size(100, 35);
                btnPlay.BackColor = Color.FromArgb(74, 122, 246);
                btnPlay.ForeColor = Color.White;
                btnPlay.FlatStyle = FlatStyle.Flat;
                btnPlay.FlatAppearance.BorderSize = 0;
                btnPlay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnPlay.Click += (s, e) =>
                {
                    ActiveQuizForm activeForm = new ActiveQuizForm(quiz);
                    if (activeForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadQuizzes(); // Refresh list to reflect completed status and score
                    }
                };
                card.Controls.Add(btnPlay);
            }

            return card;
        }
    }
}
