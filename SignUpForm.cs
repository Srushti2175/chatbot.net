using System;
using System.Windows.Forms;
using Final_project.Models;
using Final_project.Services;

namespace Final_project
{
    public partial class SignUpForm : Form
    {
        private readonly AuthenticationService _authService;
        public bool SignUpSuccessful { get; private set; }

        public SignUpForm()
        {
            InitializeComponent();
            _authService = new AuthenticationService();
            SignUpSuccessful = false;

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
            card.Size = new System.Drawing.Size(380, 500); // taller for extra fields
            card.BackColor = System.Drawing.Color.White;
            card.Location = new System.Drawing.Point(
                (this.ClientSize.Width - card.Width) / 2,
                (this.ClientSize.Height - card.Height) / 2
            );
            card.Anchor = AnchorStyles.None;
            this.Controls.Add(card);

            // Move title
            labelTitle.Text = "Signup";
            labelTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            labelTitle.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            labelTitle.AutoSize = true;
            card.Controls.Add(labelTitle);
            
            // Approximate centering
            labelTitle.Location = new System.Drawing.Point((card.Width - 105) / 2, 30);

            // Hide old group box
            groupBoxSignUp.Visible = false;

            int startY = 80;
            
            // Full Name
            card.Controls.Add(labelFullName);
            labelFullName.Location = new System.Drawing.Point(40, startY);
            labelFullName.Font = new System.Drawing.Font("Segoe UI", 9F);
            labelFullName.ForeColor = System.Drawing.Color.Gray;
            
            card.Controls.Add(textBoxFullName);
            textBoxFullName.Location = new System.Drawing.Point(40, startY + 20);
            textBoxFullName.Size = new System.Drawing.Size(300, 30);
            textBoxFullName.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Email
            card.Controls.Add(labelEmail);
            labelEmail.Location = new System.Drawing.Point(40, startY + 60);
            labelEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            labelEmail.ForeColor = System.Drawing.Color.Gray;
            
            card.Controls.Add(textBoxEmail);
            textBoxEmail.Location = new System.Drawing.Point(40, startY + 80);
            textBoxEmail.Size = new System.Drawing.Size(300, 30);
            textBoxEmail.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Password
            card.Controls.Add(labelPassword);
            labelPassword.Location = new System.Drawing.Point(40, startY + 120);
            labelPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            labelPassword.ForeColor = System.Drawing.Color.Gray;

            card.Controls.Add(textBoxPassword);
            textBoxPassword.Location = new System.Drawing.Point(40, startY + 140);
            textBoxPassword.Size = new System.Drawing.Size(300, 30);
            textBoxPassword.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Confirm Password
            card.Controls.Add(labelConfirmPassword);
            labelConfirmPassword.Location = new System.Drawing.Point(40, startY + 180);
            labelConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            labelConfirmPassword.ForeColor = System.Drawing.Color.Gray;

            card.Controls.Add(textBoxConfirmPassword);
            textBoxConfirmPassword.Location = new System.Drawing.Point(40, startY + 200);
            textBoxConfirmPassword.Size = new System.Drawing.Size(300, 30);
            textBoxConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 12F);

            // Signup Button
            card.Controls.Add(buttonRegister);
            buttonRegister.Text = "Signup";
            buttonRegister.Location = new System.Drawing.Point(40, startY + 260);
            buttonRegister.Size = new System.Drawing.Size(300, 45);
            buttonRegister.BackColor = System.Drawing.Color.FromArgb(24, 119, 242);
            buttonRegister.FlatStyle = FlatStyle.Flat;
            buttonRegister.FlatAppearance.BorderSize = 0;
            buttonRegister.ForeColor = System.Drawing.Color.White;
            buttonRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            // Cancel/Login link (button)
            card.Controls.Add(buttonCancel);
            buttonCancel.Text = "Already have an account? Login";
            buttonCancel.Location = new System.Drawing.Point(40, startY + 320);
            buttonCancel.Size = new System.Drawing.Size(300, 30);
            buttonCancel.BackColor = System.Drawing.Color.Transparent;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.FlatAppearance.BorderSize = 0;
            buttonCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            buttonCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            buttonCancel.ForeColor = System.Drawing.Color.FromArgb(24, 119, 242);
            buttonCancel.Font = new System.Drawing.Font("Segoe UI", 9F);
            buttonCancel.Cursor = Cursors.Hand;

            // Status
            card.Controls.Add(labelStatus);
            labelStatus.Location = new System.Drawing.Point(40, startY + 360);
            labelStatus.AutoSize = false;
            labelStatus.Size = new System.Drawing.Size(300, 40);
            labelStatus.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        }

        private void ButtonRegister_Click(object sender, EventArgs e)
        {
            string fullName = textBoxFullName.Text.Trim();
            string email = textBoxEmail.Text.Trim();
            string password = textBoxPassword.Text;
            string confirmPassword = textBoxConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                labelStatus.ForeColor = System.Drawing.Color.Red;
                labelStatus.Text = "Full name is required.";
                return;
            }

            if (password != confirmPassword)
            {
                labelStatus.ForeColor = System.Drawing.Color.Red;
                labelStatus.Text = "Passwords do not match.";
                return;
            }

            string preferences = "";
            using (var onboarding = new OnboardingForm())
            {
                if (onboarding.ShowDialog() == DialogResult.OK)
                {
                    preferences = onboarding.UserPreferences;
                }
                else
                {
                    // User cancelled onboarding, abort signup
                    return;
                }
            }

            var (success, message, user) = _authService.Register(email, fullName, password, preferences);

            if (success)
            {
                labelStatus.ForeColor = System.Drawing.Color.Green;
                labelStatus.Text = message;
                MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SignUpSuccessful = true;
                this.Close();
            }
            else
            {
                labelStatus.ForeColor = System.Drawing.Color.Red;
                labelStatus.Text = message;
                MessageBox.Show(message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
