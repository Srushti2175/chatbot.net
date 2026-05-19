using System;
using System.Collections.Generic;
using System.Configuration; // Added to read from App.config
using System.Windows.Forms;
using Final_project.Models;
using Final_project.Services;

namespace Final_project
{
    public partial class ChatForm : Form
    {
        private readonly User _currentUser;
        private readonly DatabaseHelper _dbHelper;
        private readonly GeminiService _geminiService;
        private string _sessionId;
        private List<(string role, string message)> _conversationHistory;
        private bool _isSessionSaved = false;

        public ChatForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _dbHelper = new DatabaseHelper();

            // Retrieve the API key dynamically from your App.config settings securely
            string apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
            _geminiService = new GeminiService(apiKey);

            _sessionId = Guid.NewGuid().ToString();
            _conversationHistory = new List<(string, string)>();

            labelWelcome.Text = $"Welcome, {_currentUser.FullName}! Ask me anything about your studies.";
            _isSessionSaved = false;

            ApplyModernTheme();
        }

        // Changed method signature to async void for modern UI asynchronous handling
        private async void ButtonSend_Click(object sender, EventArgs e)
        {
            string userMessage = textBoxUserInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(userMessage))
            {
                MessageBox.Show("Please type a message.", "Empty Message", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddChatMessage("user", userMessage);
            string currentUserMessage = userMessage;
            textBoxUserInput.Clear();
            textBoxUserInput.Enabled = false;
            buttonSend.Enabled = false;
            labelStatus.Text = "Thinking...";
            labelStatus.ForeColor = System.Drawing.Color.Blue;

            try
            {
                // Check if user is greeting
                if (ContentFilter.IsGreeting(userMessage))
                {
                    string greetingResponse = ContentFilter.GetGreetingResponse();
                    OnGeminiResponse(greetingResponse, currentUserMessage);
                    return;
                }

                // Check if the question is about blocked topics
                if (ContentFilter.IsBlocked(userMessage))
                {
                    // Blocked topic, show reminder message
                    string blockedResponse = ContentFilter.GetBlockedTopicMessage();
                    OnGeminiResponse(blockedResponse, currentUserMessage);
                    return;
                }

                // Question is allowed - send to Gemini API
                string response = await _geminiService.GetResponseAsync(userMessage, _conversationHistory);
                OnGeminiResponse(response, currentUserMessage);
            }
            catch (Exception ex)
            {
                OnGeminiResponse($"Error fetching response: {ex.Message}", currentUserMessage);
            }
        }

        private void OnGeminiResponse(string response, string userMessage)
        {
            // Extract quiz if present
            string quizPattern = @"\[\[QUIZ_JSON:\s*(\{.*?\})\s*\]\]";
            var match = System.Text.RegularExpressions.Regex.Match(response, quizPattern, System.Text.RegularExpressions.RegexOptions.Singleline);
            if (match.Success)
            {
                string json = match.Groups[1].Value;
                
                try
                {
                    string titleMatch = System.Text.RegularExpressions.Regex.Match(json, @"""title""\s*:\s*""(.*?)""").Groups[1].Value;
                    string title = string.IsNullOrWhiteSpace(titleMatch) ? "New Quiz" : titleMatch;
                    
                    var quiz = new Final_project.Models.Quiz
                    {
                        UserId = _currentUser.Id,
                        Title = title,
                        QuestionsJson = json,
                        Status = "Pending",
                        CreatedAt = DateTime.Now
                    };
                    var dbHelper = new Final_project.Models.DatabaseHelper();
                    dbHelper.InsertQuiz(quiz);
                    
                    response = response.Replace(match.Value, "\n\n🎯 **I have generated a quiz for you!** Click the 'Quizzes' button in the sidebar to take it.").Trim();
                }
                catch (Exception ex)
                {
                    response = response.Replace(match.Value, "\n\n(Error parsing quiz: " + ex.Message + ")").Trim();
                }
            }

            AddChatMessage("assistant", response);
            textBoxUserInput.Enabled = true;
            buttonSend.Enabled = true;
            textBoxUserInput.Focus();
            labelStatus.Text = "Ready";
            labelStatus.ForeColor = System.Drawing.Color.Green;

            // Save to database
            SaveConversationToDatabase("user", userMessage);
            SaveConversationToDatabase("assistant", response);
        }

        private void AddChatMessage(string role, string message)
        {
            _conversationHistory.Add((role, message));

            if (_welcomePanel != null && _welcomePanel.Visible)
            {
                _welcomePanel.Visible = false;
            }

            if (_chatPanel == null) return;

            bool isUser = (role == "user");

            Panel bubbleContainer = new Panel();
            bubbleContainer.Width = _chatPanel.ClientSize.Width - 30; // Leave space for scrollbar

            // Create inner bubble
            Panel bubble = new Panel();
            bubble.MaximumSize = new System.Drawing.Size(bubbleContainer.Width - 50, 0);

            Label lblText = new Label();
            lblText.Text = message;
            lblText.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblText.MaximumSize = new System.Drawing.Size(bubble.MaximumSize.Width - 20, 0);
            lblText.AutoSize = true;
            lblText.Location = new System.Drawing.Point(20, 35);

            Label lblName = new Label();
            lblName.Text = isUser ? _currentUser.FullName : "Assistant";
            lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblName.AutoSize = true;
            
            Label lblTime = new Label();
            lblTime.Text = DateTime.Now.ToString("HH:mm");
            lblTime.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblTime.AutoSize = true;

            // Avatars
            Label avatar = new Label();
            avatar.Size = new System.Drawing.Size(30, 30);
            avatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            avatar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            avatar.ForeColor = System.Drawing.Color.White;
            avatar.Text = isUser ? _currentUser.FullName.Substring(0, 1).ToUpper() : "AI";
            avatar.BackColor = isUser ? System.Drawing.Color.DarkOrange : System.Drawing.Color.MediumPurple;
            avatar.Paint += Avatar_Paint;

            bubble.Controls.Add(lblText);
            bubble.Controls.Add(lblName);
            bubble.Controls.Add(lblTime);
            
            var textSize = lblText.GetPreferredSize(new System.Drawing.Size(bubble.MaximumSize.Width - 40, 0));
            
            bubble.Height = textSize.Height + 55;
            bubble.Width = textSize.Width + 40;
            if (bubble.Width < 200) bubble.Width = 200;

            bubbleContainer.Height = bubble.Height + 20;

            if (isUser)
            {
                bubble.BackColor = System.Drawing.Color.FromArgb(100, 149, 237); // Cornflower blue
                lblText.ForeColor = System.Drawing.Color.White;
                lblName.ForeColor = System.Drawing.Color.White;
                lblTime.ForeColor = System.Drawing.Color.WhiteSmoke;

                bubble.Location = new System.Drawing.Point(bubbleContainer.Width - bubble.Width - 45, 10);
                lblName.Location = new System.Drawing.Point(bubble.Width - lblName.Width - 10, 10);
                lblTime.Location = new System.Drawing.Point(10, 10);
                avatar.Location = new System.Drawing.Point(bubbleContainer.Width - 35, bubble.Top + 5);
            }
            else
            {
                bubble.BackColor = System.Drawing.Color.FromArgb(245, 246, 248); // Very light gray
                bubble.BorderStyle = BorderStyle.FixedSingle;
                lblText.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
                lblName.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
                lblTime.ForeColor = System.Drawing.Color.Gray;

                bubble.Location = new System.Drawing.Point(50, 10);
                lblName.Location = new System.Drawing.Point(10, 10);
                lblTime.Location = new System.Drawing.Point(bubble.Width - lblTime.Width - 10, 10);
                avatar.Location = new System.Drawing.Point(10, bubble.Top + 5);
            }

            bubbleContainer.Controls.Add(bubble);
            bubbleContainer.Controls.Add(avatar);

            _chatPanel.Controls.Add(bubbleContainer);
            _chatPanel.ScrollControlIntoView(bubbleContainer);
        }

        private void Avatar_Paint(object sender, PaintEventArgs e)
        {
            Label l = sender as Label;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, l.Width, l.Height);
            l.Region = new System.Drawing.Region(path);
        }

        private void SaveConversationToDatabase(string role, string message)
        {
            try
            {
                if (!_isSessionSaved)
                {
                    var session = new Session
                    {
                        UserId = _currentUser.Id,
                        SessionId = _sessionId,
                        Title = $"Chat - {DateTime.Now:MMM dd, yyyy HH:mm}",
                        CreatedAt = DateTime.Now,
                        LastMessageAt = DateTime.Now,
                        MessageCount = 0
                    };
                    _dbHelper.InsertSession(session);
                    _isSessionSaved = true;

                    // Save the initial greeting as well, so it appears in history
                    var greetingConv = new Conversation
                    {
                        UserId = _currentUser.Id,
                        Role = "assistant",
                        Message = "Hi there! I'm your AI study buddy. How can I help you today?",
                        SessionId = _sessionId,
                        CreatedAt = DateTime.Now.AddSeconds(-1)
                    };
                    _dbHelper.InsertConversation(greetingConv);

                    // Reload sidebar history to show the newly created session
                    LoadSidebarHistory();
                }

                var conversation = new Conversation
                {
                    UserId = _currentUser.Id,
                    Role = role,
                    Message = message,
                    SessionId = _sessionId,
                    CreatedAt = DateTime.Now
                };

                _dbHelper.InsertConversation(conversation);
            }
            catch (Exception ex)
            {
                labelStatus.Text = $"Error saving: {ex.Message}";
                labelStatus.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void ButtonLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void ButtonHistory_Click(object sender, EventArgs e)
        {
            using (ChatHistoryForm historyForm = new ChatHistoryForm(_currentUser))
            {
                var result = historyForm.ShowDialog();

                if (result == DialogResult.OK && historyForm.LoadSession)
                {
                    LoadPreviousSession(historyForm.SelectedSessionId);
                }
            }
        }

        private void ButtonNewChat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Start a new chat session? Your current conversation will be saved.", 
                "New Chat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                SaveCurrentSessionMetadata();
                StartNewChatSession();
            }
        }

        private void LoadPreviousSession(string sessionId)
        {
            try
            {
                // Clear current chat
                if (_chatPanel != null) _chatPanel.Controls.Clear();
                if (_welcomePanel != null) _welcomePanel.Visible = false;
                _conversationHistory.Clear();

                // Load conversations from database
                var conversations = _dbHelper.GetSessionConversations(sessionId);

                if (conversations.Count == 0)
                {
                    MessageBox.Show("No messages found for this session.", "Empty Session", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Set the session ID
                _sessionId = sessionId;
                _isSessionSaved = true;

                // Reload all messages
                foreach (var conv in conversations)
                {
                    AddChatMessage(conv.Role, conv.Message);
                }

                labelWelcome.Text = $"Welcome, {_currentUser.FullName}! Continuing previous chat...";
                labelStatus.Text = "Ready";
                labelStatus.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading session: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartNewChatSession()
        {
            try
            {
                // Clear the chat display
                if (_chatPanel != null) _chatPanel.Controls.Clear();
                if (_welcomePanel != null) _welcomePanel.Visible = true;
                _conversationHistory.Clear();

                // Create new session ID
                _sessionId = Guid.NewGuid().ToString();

                _isSessionSaved = false;

                // Reset the welcome message
                labelWelcome.Text = $"Welcome, {_currentUser.FullName}! Ask me anything about your studies.";

                labelStatus.Text = "Ready";
                labelStatus.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error starting new session: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveCurrentSessionMetadata()
        {
            try
            {
                if (_isSessionSaved)
                {
                    _dbHelper.UpdateSessionMetadata(_sessionId, DateTime.Now, _conversationHistory.Count);
                }
            }
            catch (Exception ex)
            {
                labelStatus.Text = $"Warning: Could not save session: {ex.Message}";
            }
        }

        private void ChatForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Save session metadata when closing
            SaveCurrentSessionMetadata();
        }


        private void ChatForm_Load(object sender, EventArgs e)
        {

        }

        private ListBox _listBoxHistory;
        private FlowLayoutPanel _chatPanel;
        private Panel _welcomePanel;

        private void ApplyModernTheme()
        {
            this.ClientSize = new System.Drawing.Size(1000, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.WindowState = FormWindowState.Maximized;

            // Remove existing Docks
            panelHeader.Dock = DockStyle.None;
            panelBottom.Dock = DockStyle.None;
            richTextBoxChat.Dock = DockStyle.None;

            // 1. Sidebar (Left)
            Panel sidebar = new Panel();
            sidebar.Width = 240;
            sidebar.Dock = DockStyle.Left;
            sidebar.BackColor = System.Drawing.Color.FromArgb(248, 249, 250); // Light gray
            this.Controls.Add(sidebar);

            // Workspace / App Title
            labelTitle.Parent = sidebar;
            labelTitle.Text = "Student Copilot";
            labelTitle.Location = new System.Drawing.Point(20, 20);
            labelTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            labelTitle.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            labelTitle.AutoSize = true;

            // Welcome Text
            labelWelcome.Parent = sidebar;
            labelWelcome.Location = new System.Drawing.Point(20, 50);
            labelWelcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            labelWelcome.ForeColor = System.Drawing.Color.Gray;

            // New Chat Button
            buttonNewChat.Parent = sidebar;
            buttonNewChat.Location = new System.Drawing.Point(20, 90);
            buttonNewChat.Size = new System.Drawing.Size(200, 40);
            buttonNewChat.BackColor = System.Drawing.Color.FromArgb(74, 122, 246);
            buttonNewChat.ForeColor = System.Drawing.Color.White;
            buttonNewChat.FlatStyle = FlatStyle.Flat;
            buttonNewChat.FlatAppearance.BorderSize = 0;
            buttonNewChat.Text = "+ New chat";
            buttonNewChat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            buttonNewChat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // History Label
            Label lblHistory = new Label();
            lblHistory.Text = "Recent History";
            lblHistory.Location = new System.Drawing.Point(20, 150);
            lblHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblHistory.ForeColor = System.Drawing.Color.Gray;
            lblHistory.AutoSize = true;
            sidebar.Controls.Add(lblHistory);

            // History ListBox
            _listBoxHistory = new ListBox();
            _listBoxHistory.Location = new System.Drawing.Point(20, 180);
            _listBoxHistory.Size = new System.Drawing.Size(200, 230); // Leaves room for buttons at bottom
            _listBoxHistory.BorderStyle = BorderStyle.None;
            _listBoxHistory.BackColor = sidebar.BackColor;
            _listBoxHistory.Font = new System.Drawing.Font("Segoe UI", 10F);
            _listBoxHistory.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            _listBoxHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _listBoxHistory.SelectedIndexChanged += ListBoxHistory_SelectedIndexChanged;
            sidebar.Controls.Add(_listBoxHistory);

            // Quizzes Button
            Button buttonQuizzes = new Button();
            buttonQuizzes.Location = new System.Drawing.Point(20, this.ClientSize.Height - 140);
            buttonQuizzes.Size = new System.Drawing.Size(200, 30);
            buttonQuizzes.BackColor = System.Drawing.Color.Transparent;
            buttonQuizzes.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            buttonQuizzes.FlatStyle = FlatStyle.Flat;
            buttonQuizzes.FlatAppearance.BorderSize = 0;
            buttonQuizzes.Text = "📝 Quizzes";
            buttonQuizzes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            buttonQuizzes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonQuizzes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonQuizzes.Click += ButtonQuizzes_Click;
            sidebar.Controls.Add(buttonQuizzes);

            // Generate Quiz Button
            Button buttonGenerateQuiz = new Button();
            buttonGenerateQuiz.Location = new System.Drawing.Point(20, this.ClientSize.Height - 170);
            buttonGenerateQuiz.Size = new System.Drawing.Size(200, 30);
            buttonGenerateQuiz.BackColor = System.Drawing.Color.Transparent;
            buttonGenerateQuiz.ForeColor = System.Drawing.Color.FromArgb(41, 128, 185);
            buttonGenerateQuiz.FlatStyle = FlatStyle.Flat;
            buttonGenerateQuiz.FlatAppearance.BorderSize = 0;
            buttonGenerateQuiz.Text = "➕ Generate Quiz";
            buttonGenerateQuiz.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            buttonGenerateQuiz.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonGenerateQuiz.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonGenerateQuiz.Click += ButtonGenerateQuiz_Click;
            sidebar.Controls.Add(buttonGenerateQuiz);

            // Full History Button
            buttonHistory.Parent = sidebar;
            buttonHistory.Location = new System.Drawing.Point(20, this.ClientSize.Height - 100);
            buttonHistory.Size = new System.Drawing.Size(200, 30);
            buttonHistory.BackColor = System.Drawing.Color.Transparent;
            buttonHistory.ForeColor = System.Drawing.Color.Gray;
            buttonHistory.FlatStyle = FlatStyle.Flat;
            buttonHistory.FlatAppearance.BorderSize = 0;
            buttonHistory.Text = "Full History";
            buttonHistory.Font = new System.Drawing.Font("Segoe UI", 10F);
            buttonHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonHistory.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // Logout Button
            buttonLogout.Parent = sidebar;
            buttonLogout.Location = new System.Drawing.Point(20, this.ClientSize.Height - 60);
            buttonLogout.Size = new System.Drawing.Size(200, 30);
            buttonLogout.BackColor = System.Drawing.Color.Transparent;
            buttonLogout.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
            buttonLogout.FlatStyle = FlatStyle.Flat;
            buttonLogout.FlatAppearance.BorderSize = 0;
            buttonLogout.Text = "Logout";
            buttonLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            buttonLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            buttonLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // 2. Main Area (Right)
            Panel mainArea = new Panel();
            mainArea.Dock = DockStyle.Fill;
            mainArea.BackColor = System.Drawing.Color.White;
            this.Controls.Add(mainArea);
            mainArea.BringToFront();

            // Bottom input panel
            panelBottom.Parent = mainArea;
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Height = 100;
            panelBottom.BackColor = System.Drawing.Color.White;
            panelBottom.BorderStyle = BorderStyle.None;

            // Input box styling
            textBoxUserInput.Location = new System.Drawing.Point(40, 20);
            textBoxUserInput.Size = new System.Drawing.Size(mainArea.Width - 180, 50); // leaves space for send btn
            textBoxUserInput.Font = new System.Drawing.Font("Segoe UI", 12F);
            textBoxUserInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // Send Button
            buttonSend.Location = new System.Drawing.Point(mainArea.Width - 120, 20);
            buttonSend.Size = new System.Drawing.Size(80, 50);
            buttonSend.BackColor = System.Drawing.Color.FromArgb(74, 122, 246);
            buttonSend.ForeColor = System.Drawing.Color.White;
            buttonSend.FlatStyle = FlatStyle.Flat;
            buttonSend.FlatAppearance.BorderSize = 0;
            buttonSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            labelStatus.Parent = panelBottom;
            labelStatus.Location = new System.Drawing.Point(40, 75);

            // Chat text area
            Panel chatContainer = new Panel();
            chatContainer.BackColor = System.Drawing.Color.White;
            mainArea.Controls.Add(chatContainer);
            chatContainer.Location = new System.Drawing.Point(0, 0);
            chatContainer.Size = new System.Drawing.Size(mainArea.Width, mainArea.Height - 100);
            chatContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            _chatPanel = new FlowLayoutPanel();
            _chatPanel.Dock = DockStyle.Fill;
            _chatPanel.AutoScroll = true;
            _chatPanel.FlowDirection = FlowDirection.TopDown;
            _chatPanel.WrapContents = false;
            _chatPanel.BackColor = System.Drawing.Color.White;
            _chatPanel.Padding = new Padding(20, 20, 20, 40);
            chatContainer.Controls.Add(_chatPanel);
            
            _welcomePanel = new Panel();
            _welcomePanel.Size = new System.Drawing.Size(400, 200);
            _welcomePanel.BackColor = System.Drawing.Color.White;
            _welcomePanel.Location = new System.Drawing.Point((this.ClientSize.Width - 240 - _welcomePanel.Width) / 2, 80);
            _welcomePanel.Anchor = AnchorStyles.Top;
            chatContainer.Controls.Add(_welcomePanel);
            _welcomePanel.BringToFront();

            Label lblWelcomeIcon = new Label();
            lblWelcomeIcon.Text = "✨";
            lblWelcomeIcon.Font = new System.Drawing.Font("Segoe UI", 36F);
            lblWelcomeIcon.AutoSize = true;
            lblWelcomeIcon.Location = new System.Drawing.Point(160, 20);
            lblWelcomeIcon.ForeColor = System.Drawing.Color.FromArgb(74, 122, 246);
            _welcomePanel.Controls.Add(lblWelcomeIcon);

            Label lblWelcomeTitle = new Label();
            lblWelcomeTitle.Text = "Ask Assistant";
            lblWelcomeTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            lblWelcomeTitle.ForeColor = System.Drawing.Color.FromArgb(74, 122, 246);
            lblWelcomeTitle.AutoSize = true;
            lblWelcomeTitle.Location = new System.Drawing.Point(100, 80);
            _welcomePanel.Controls.Add(lblWelcomeTitle);

            Label lblWelcomeSub = new Label();
            lblWelcomeSub.Text = "Try a prompt below to get started.";
            lblWelcomeSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblWelcomeSub.ForeColor = System.Drawing.Color.Gray;
            lblWelcomeSub.AutoSize = true;
            lblWelcomeSub.Location = new System.Drawing.Point(90, 130);
            _welcomePanel.Controls.Add(lblWelcomeSub);

            // Hide old controls
            richTextBoxChat.Visible = false;
            panelHeader.Visible = false;

            LoadSidebarHistory();
        }

        private void LoadSidebarHistory()
        {
            try
            {
                var sessions = _dbHelper.GetUserSessions(_currentUser.Id);
                _listBoxHistory.Items.Clear();
                foreach (var s in sessions)
                {
                    _listBoxHistory.Items.Add(new SessionItem { Id = s.SessionId, Title = s.Title });
                }
            }
            catch { }
        }

        private void ListBoxHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_listBoxHistory.SelectedItem is SessionItem item)
            {
                // Only load if not already the current session
                if (item.Id != _sessionId)
                {
                    SaveCurrentSessionMetadata();
                    LoadPreviousSession(item.Id);
                }
            }
        }

        private void ButtonQuizzes_Click(object sender, EventArgs e)
        {
            var quizForm = new QuizDashboardForm(_currentUser);
            quizForm.ShowDialog();
        }

        private void ButtonGenerateQuiz_Click(object sender, EventArgs e)
        {
            string apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
            using (var form = new QuizCreatorForm(_currentUser, apiKey))
            {
                var res = form.ShowDialog();
                if (res == DialogResult.OK)
                {
                    // Optionally refresh quiz dashboard or notify user
                }
            }
        }

        private class SessionItem
        {
            public string Id { get; set; }
            public string Title { get; set; }
            public override string ToString() => Title;
        }
    }
}