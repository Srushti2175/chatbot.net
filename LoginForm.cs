using System;
using System.Windows.Forms;
using Final_project.Models;
using Final_project.Services;

namespace Final_project
{
    public partial class LoginForm : Form
    {
        private readonly AuthenticationService _authService;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthenticationService();

            // Initialize database on form load
            try
            {
                var dbHelper = new DatabaseHelper();
                dbHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Warning: Could not initialize database. " + ex.Message, "Database Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            ApplyModernTheme();
        }

        private void ApplyModernTheme()
        {
            this.ClientSize = new System.Drawing.Size(1000, 540);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(74, 122, 246);
            this.WindowState = FormWindowState.Maximized;

            // Create White Card
            Panel card = new Panel();
            card.Size = new System.Drawing.Size(380, 420);
            card.BackColor = System.Drawing.Color.White;
            card.Location = new System.Drawing.Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2
            );
            card.Anchor = AnchorStyles.None;
            this.Controls.Add(card);

            // Move title
            labelTitle.Text = "Login";
            labelTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            labelTitle.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            labelTitle.AutoSize = true;
            card.Controls.Add(labelTitle);
            
            // We need to wait for layout to get exact width, but we can approximate or center it properly.
            // A quick trick:
            labelTitle.Location = new System.Drawing.Point((card.Width - 85) / 2, 40);

            // Hide old group box
            groupBoxLogin.Visible = false;

            // Move and style controls
            int startY = 110;
            
            // Email
            card.Controls.Add(labelEmail);
            labelEmail.Location = new System.Drawing.Point(40, startY);
            labelEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            labelEmail.ForeColor = System.Drawing.Color.Gray;
            
            card.Controls.Add(textBoxEmail);
            textBoxEmail.Location = new System.Drawing.Point(40, startY + 20);
            textBoxEmail.Size = new System.Drawing.Size(300, 30);
            textBoxEmail.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Password
            card.Controls.Add(labelPassword);
            labelPassword.Location = new System.Drawing.Point(40, startY + 70);
            labelPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            labelPassword.ForeColor = System.Drawing.Color.Gray;

            card.Controls.Add(textBoxPassword);
            textBoxPassword.Location = new System.Drawing.Point(40, startY + 90);
            textBoxPassword.Size = new System.Drawing.Size(300, 30);
            textBoxPassword.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Login Button
            card.Controls.Add(buttonLogin);
            buttonLogin.Location = new System.Drawing.Point(40, startY + 150);
            buttonLogin.Size = new System.Drawing.Size(300, 45);
            buttonLogin.BackColor = System.Drawing.Color.FromArgb(24, 119, 242);
            buttonLogin.FlatStyle = FlatStyle.Flat;
            buttonLogin.FlatAppearance.BorderSize = 0;
            buttonLogin.ForeColor = System.Drawing.Color.White;
            buttonLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            // Sign Up link (button)
            card.Controls.Add(buttonSignUp);
            buttonSignUp.Text = "Don't have an account? Signup";
            buttonSignUp.Location = new System.Drawing.Point(40, startY + 210);
            buttonSignUp.Size = new System.Drawing.Size(300, 30);
            buttonSignUp.BackColor = System.Drawing.Color.Transparent;
            buttonSignUp.FlatStyle = FlatStyle.Flat;
            buttonSignUp.FlatAppearance.BorderSize = 0;
            buttonSignUp.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            buttonSignUp.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            buttonSignUp.ForeColor = System.Drawing.Color.FromArgb(24, 119, 242);
            buttonSignUp.Font = new System.Drawing.Font("Segoe UI", 9F);
            buttonSignUp.Cursor = Cursors.Hand;

            // Status
            card.Controls.Add(labelStatus);
            labelStatus.Location = new System.Drawing.Point(40, startY + 250);
            labelStatus.AutoSize = false;
            labelStatus.Size = new System.Drawing.Size(300, 40);
            labelStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        }

        private void ButtonLogin_Click(object sender, EventArgs e)
        {
            string email = textBoxEmail.Text.Trim();
            string password = textBoxPassword.Text;

            var (success, message, user) = _authService.Login(email, password);

            if (success)
            {
                labelStatus.ForeColor = System.Drawing.Color.Green;
                labelStatus.Text = message;
                MessageBox.Show($"Welcome, {user.FullName}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open chat form
                ChatForm chatForm = new ChatForm(user);
                chatForm.Show();
                this.Hide();
            }
            else
            {
                labelStatus.ForeColor = System.Drawing.Color.Red;
                labelStatus.Text = message;
                MessageBox.Show(message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonSignUp_Click(object sender, EventArgs e)
        {
            SignUpForm signUpForm = new SignUpForm();
            signUpForm.ShowDialog();

            if (signUpForm.SignUpSuccessful)
            {
                textBoxEmail.Clear();
                textBoxPassword.Clear();
                labelStatus.ForeColor = System.Drawing.Color.Green;
                labelStatus.Text = "Sign up successful! Please log in.";
            }
        }
    }
}
