using System;
using System.Windows.Forms;
using Final_project.Models;

namespace Final_project
{
    public class OnboardingForm : Form
    {
        public string UserPreferences { get; private set; }

        private ComboBox cmbField;
        private TextBox txtYear;
        private TextBox txtFavSubject;
        private TextBox txtDiffSubject;
        private ComboBox cmbLearningStyle;
        private ComboBox cmbResponseLength;
        private Button btnComplete;

        public OnboardingForm()
        {
            this.ClientSize = new System.Drawing.Size(600, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 248);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Personalize Your Assistant";

            Panel card = new Panel();
            card.Size = new System.Drawing.Size(500, 600);
            card.BackColor = System.Drawing.Color.White;
            card.Location = new System.Drawing.Point(50, 40);
            
            // Add rounded corners visually if possible, or just flat design
            card.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(card);

            Label lblTitle = new Label();
            lblTitle.Text = "Welcome! Let's personalize your AI.";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new System.Drawing.Point(40, 30);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(74, 122, 246);
            card.Controls.Add(lblTitle);

            int startY = 90;
            int gap = 65;

            // Field of Study
            Label lblField = new Label() { Text = "1. What is your field of study?", Location = new System.Drawing.Point(40, startY), Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold), AutoSize = true };
            cmbField = new ComboBox() { Location = new System.Drawing.Point(40, startY + 25), Size = new System.Drawing.Size(420, 30), Font = new System.Drawing.Font("Segoe UI", 11F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbField.Items.AddRange(new string[] { "Engineering", "Medical", "Commerce", "Arts", "Science", "Other" });
            cmbField.SelectedIndex = 0;
            card.Controls.Add(lblField); card.Controls.Add(cmbField);
            startY += gap;

            // Year / Semester
            Label lblYear = new Label() { Text = "2. Which year / semester are you in?", Location = new System.Drawing.Point(40, startY), Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold), AutoSize = true };
            txtYear = new TextBox() { Location = new System.Drawing.Point(40, startY + 25), Size = new System.Drawing.Size(420, 30), Font = new System.Drawing.Font("Segoe UI", 11F) };
            card.Controls.Add(lblYear); card.Controls.Add(txtYear);
            startY += gap;

            // Favourite Subject
            Label lblFav = new Label() { Text = "3. What is your favourite subject?", Location = new System.Drawing.Point(40, startY), Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold), AutoSize = true };
            txtFavSubject = new TextBox() { Location = new System.Drawing.Point(40, startY + 25), Size = new System.Drawing.Size(420, 30), Font = new System.Drawing.Font("Segoe UI", 11F) };
            card.Controls.Add(lblFav); card.Controls.Add(txtFavSubject);
            startY += gap;

            // Difficult Subject
            Label lblDiff = new Label() { Text = "4. Which subject do you find most difficult?", Location = new System.Drawing.Point(40, startY), Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold), AutoSize = true };
            txtDiffSubject = new TextBox() { Location = new System.Drawing.Point(40, startY + 25), Size = new System.Drawing.Size(420, 30), Font = new System.Drawing.Font("Segoe UI", 11F) };
            card.Controls.Add(lblDiff); card.Controls.Add(txtDiffSubject);
            startY += gap;

            // Learning Style
            Label lblLearn = new Label() { Text = "5. How do you prefer to learn?", Location = new System.Drawing.Point(40, startY), Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold), AutoSize = true };
            cmbLearningStyle = new ComboBox() { Location = new System.Drawing.Point(40, startY + 25), Size = new System.Drawing.Size(420, 30), Font = new System.Drawing.Font("Segoe UI", 11F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbLearningStyle.Items.AddRange(new string[] { "Explanation", "Examples", "Step-by-step" });
            cmbLearningStyle.SelectedIndex = 0;
            card.Controls.Add(lblLearn); card.Controls.Add(cmbLearningStyle);
            startY += gap;

            // Response Length
            Label lblLength = new Label() { Text = "6. Do you want short or detailed answers?", Location = new System.Drawing.Point(40, startY), Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold), AutoSize = true };
            cmbResponseLength = new ComboBox() { Location = new System.Drawing.Point(40, startY + 25), Size = new System.Drawing.Size(420, 30), Font = new System.Drawing.Font("Segoe UI", 11F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbResponseLength.Items.AddRange(new string[] { "Short answers", "Detailed answers" });
            cmbResponseLength.SelectedIndex = 1; // Default to detailed
            card.Controls.Add(lblLength); card.Controls.Add(cmbResponseLength);
            startY += gap + 10;

            btnComplete = new Button();
            btnComplete.Text = "Complete Setup";
            btnComplete.Location = new System.Drawing.Point(40, startY);
            btnComplete.Size = new System.Drawing.Size(420, 50);
            btnComplete.BackColor = System.Drawing.Color.FromArgb(74, 122, 246);
            btnComplete.ForeColor = System.Drawing.Color.White;
            btnComplete.FlatStyle = FlatStyle.Flat;
            btnComplete.FlatAppearance.BorderSize = 0;
            btnComplete.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnComplete.Click += BtnComplete_Click;
            card.Controls.Add(btnComplete);
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtYear.Text) || string.IsNullOrWhiteSpace(txtFavSubject.Text) || string.IsNullOrWhiteSpace(txtDiffSubject.Text))
            {
                MessageBox.Show("Please fill out all fields so we can personalize your experience.", "Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserPreferences = $"Field of Study: {cmbField.Text}\n" +
                              $"Year/Semester: {txtYear.Text}\n" +
                              $"Favourite Subject: {txtFavSubject.Text}\n" +
                              $"Difficult Subject: {txtDiffSubject.Text}\n" +
                              $"Learning Style: {cmbLearningStyle.Text}\n" +
                              $"Response Length: {cmbResponseLength.Text}";
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
