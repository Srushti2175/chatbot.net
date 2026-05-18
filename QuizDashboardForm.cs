using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using Final_project.Models;

namespace Final_project
{
    public class QuizDashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly DatabaseHelper _dbHelper;
        private FlowLayoutPanel panelPending;
        private FlowLayoutPanel panelCompleted;

        public QuizDashboardForm(User user)
        {
            _currentUser = user;
            _dbHelper = new DatabaseHelper();

            this.ClientSize = new System.Drawing.Size(1000, 600);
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

            // Left Section Panel (Not Given Quizzes)
            Panel leftPanel = new Panel();
            leftPanel.Location = new Point(40, 80);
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
            rightPanel.Location = new Point(520, 80);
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
                    lblEmpty.Text = "No pending quizzes! Ask Copilot to create one in chat.";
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
