using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Final_project.Models;

namespace Final_project
{
    public class ActiveQuizForm : Form
    {
        private readonly Quiz _quiz;
        private readonly DatabaseHelper _dbHelper;
        private List<QuizQuestion> _questions;
        private int _currentIndex = 0;
        private int _score = 0;
        private string _selectedAnswer = "";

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
                MessageBox.Show("Could not load questions for this quiz.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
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

            // Check Answer
            var currentQuestion = _questions[_currentIndex];
            string correct = currentQuestion.Answer.Trim();

            // Support both direct matching ("A") and matching full option text
            bool isCorrect = false;
            if (_selectedAnswer.Trim().Equals(correct, StringComparison.OrdinalIgnoreCase))
            {
                isCorrect = true;
            }
            else if (_selectedAnswer.StartsWith(correct + ".", StringComparison.OrdinalIgnoreCase) || 
                     _selectedAnswer.StartsWith(correct + ")", StringComparison.OrdinalIgnoreCase))
            {
                isCorrect = true;
            }

            if (isCorrect) _score++;

            _currentIndex++;

            if (_currentIndex < _questions.Count)
            {
                DisplayQuestion();
            }
            else
            {
                // Finished
                progressBar.Value = _questions.Count;
                string finalScore = $"{_score}/{_questions.Count}";
                _dbHelper.UpdateQuizScore(_quiz.Id, finalScore);

                MessageBox.Show($"Congratulations! You completed the quiz!\n\nYour Score: {finalScore}", "Quiz Completed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private List<QuizQuestion> ParseQuestions(string json)
        {
            var list = new List<QuizQuestion>();
            try
            {
                int questionsStart = json.IndexOf("\"questions\"");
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
                    
                    string qText = System.Text.RegularExpressions.Regex.Match(blockText, @"""q""\s*:\s*""(.*?)""").Groups[1].Value;
                    string ans = System.Text.RegularExpressions.Regex.Match(blockText, @"""answer""\s*:\s*""(.*?)""").Groups[1].Value;
                    
                    var q = new QuizQuestion { QuestionText = qText, Answer = ans };
                    
                    string optionsRaw = System.Text.RegularExpressions.Regex.Match(blockText, @"""options""\s*:\s*\[(.*?)\]", System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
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
}
