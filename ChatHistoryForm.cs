using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Final_project.Models;

namespace Final_project
{
    public partial class ChatHistoryForm : Form
    {
        private readonly User _currentUser;
        private readonly DatabaseHelper _dbHelper;
        private List<Session> _sessions;

        public string SelectedSessionId { get; private set; }
        public bool LoadSession { get; private set; }

        public ChatHistoryForm(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _dbHelper = new DatabaseHelper();
            LoadSession = false;

            ApplyModernTheme();
            LoadSessions();
        }

        private void ApplyModernTheme()
        {
            this.ClientSize = new System.Drawing.Size(1000, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Adjust listview and buttons
            listViewSessions.Width = 940;
            listViewSessions.Height = 350;
            listViewSessions.Location = new System.Drawing.Point(30, 80);

            labelTitle.Location = new System.Drawing.Point(30, 30);
            labelNoSessions.Location = new System.Drawing.Point(
                (this.ClientSize.Width - labelNoSessions.Width) / 2,
                (this.ClientSize.Height - labelNoSessions.Height) / 2
            );

            // Align buttons to the right below listview
            int buttonY = listViewSessions.Location.Y + listViewSessions.Height + 20;
            buttonCancel.Location = new System.Drawing.Point(this.ClientSize.Width - buttonCancel.Width - 30, buttonY);
            buttonDeleteSession.Location = new System.Drawing.Point(buttonCancel.Location.X - buttonDeleteSession.Width - 15, buttonY);
            buttonLoadSession.Location = new System.Drawing.Point(buttonDeleteSession.Location.X - buttonLoadSession.Width - 15, buttonY);
        }

        private void LoadSessions()
        {
            try
            {
                _sessions = _dbHelper.GetUserSessions(_currentUser.Id);
                listViewSessions.Items.Clear();

                if (_sessions.Count == 0)
                {
                    labelNoSessions.Text = "No previous chat sessions found.";
                    labelNoSessions.Visible = true;
                    buttonLoadSession.Enabled = false;
                    buttonDeleteSession.Enabled = false;
                    return;
                }

                labelNoSessions.Visible = false;

                foreach (var session in _sessions)
                {
                    var item = new ListViewItem(new[]
                    {
                        session.Title,
                        session.MessageCount.ToString(),
                        session.CreatedAt.ToString("MMM dd, yyyy HH:mm"),
                        session.LastMessageAt.ToString("MMM dd, yyyy HH:mm")
                    });
                    item.Tag = session.SessionId;
                    listViewSessions.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading chat history: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonLoadSession_Click(object sender, EventArgs e)
        {
            if (listViewSessions.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a session to load.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SelectedSessionId = listViewSessions.SelectedItems[0].Tag.ToString();
            LoadSession = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ButtonDeleteSession_Click(object sender, EventArgs e)
        {
            if (listViewSessions.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a session to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this session? This action cannot be undone.", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string sessionId = listViewSessions.SelectedItems[0].Tag.ToString();
                    _dbHelper.DeleteSession(sessionId);
                    MessageBox.Show("Session deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSessions();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting session: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ListViewSessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonLoadSession.Enabled = listViewSessions.SelectedItems.Count > 0;
            buttonDeleteSession.Enabled = listViewSessions.SelectedItems.Count > 0;
        }

        private void ChatHistoryForm_Load(object sender, EventArgs e)
        {

        }
    }
}
