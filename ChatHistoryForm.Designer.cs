namespace Final_project
{
    partial class ChatHistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.listViewSessions = new System.Windows.Forms.ListView();
            this.columnTitle = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnMessages = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnCreated = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnLastMessage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.labelNoSessions = new System.Windows.Forms.Label();
            this.buttonLoadSession = new System.Windows.Forms.Button();
            this.buttonDeleteSession = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(27, 25);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(154, 29);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Chat History";
            // 
            // listViewSessions
            // 
            this.listViewSessions.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnTitle,
            this.columnMessages,
            this.columnCreated,
            this.columnLastMessage});
            this.listViewSessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listViewSessions.FullRowSelect = true;
            this.listViewSessions.HideSelection = false;
            this.listViewSessions.Location = new System.Drawing.Point(27, 74);
            this.listViewSessions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listViewSessions.Name = "listViewSessions";
            this.listViewSessions.Size = new System.Drawing.Size(1012, 368);
            this.listViewSessions.TabIndex = 1;
            this.listViewSessions.UseCompatibleStateImageBehavior = false;
            this.listViewSessions.View = System.Windows.Forms.View.Details;
            this.listViewSessions.SelectedIndexChanged += new System.EventHandler(this.ListViewSessions_SelectedIndexChanged);
            // 
            // columnTitle
            // 
            this.columnTitle.Text = "Session Title";
            this.columnTitle.Width = 200;
            // 
            // columnMessages
            // 
            this.columnMessages.Text = "Messages";
            this.columnMessages.Width = 80;
            // 
            // columnCreated
            // 
            this.columnCreated.Text = "Created";
            this.columnCreated.Width = 150;
            // 
            // columnLastMessage
            // 
            this.columnLastMessage.Text = "Last Message";
            this.columnLastMessage.Width = 150;
            // 
            // labelNoSessions
            // 
            this.labelNoSessions.AutoSize = true;
            this.labelNoSessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNoSessions.ForeColor = System.Drawing.Color.Gray;
            this.labelNoSessions.Location = new System.Drawing.Point(27, 185);
            this.labelNoSessions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNoSessions.Name = "labelNoSessions";
            this.labelNoSessions.Size = new System.Drawing.Size(257, 20);
            this.labelNoSessions.TabIndex = 2;
            this.labelNoSessions.Text = "No previous chat sessions found.";
            this.labelNoSessions.Visible = false;
            // 
            // buttonLoadSession
            // 
            this.buttonLoadSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.buttonLoadSession.Enabled = false;
            this.buttonLoadSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonLoadSession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLoadSession.ForeColor = System.Drawing.Color.White;
            this.buttonLoadSession.Location = new System.Drawing.Point(440, 468);
            this.buttonLoadSession.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonLoadSession.Name = "buttonLoadSession";
            this.buttonLoadSession.Size = new System.Drawing.Size(160, 43);
            this.buttonLoadSession.TabIndex = 3;
            this.buttonLoadSession.Text = "Load Session";
            this.buttonLoadSession.UseVisualStyleBackColor = false;
            this.buttonLoadSession.Click += new System.EventHandler(this.ButtonLoadSession_Click);
            // 
            // buttonDeleteSession
            // 
            this.buttonDeleteSession.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.buttonDeleteSession.Enabled = false;
            this.buttonDeleteSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDeleteSession.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDeleteSession.ForeColor = System.Drawing.Color.White;
            this.buttonDeleteSession.Location = new System.Drawing.Point(613, 468);
            this.buttonDeleteSession.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonDeleteSession.Name = "buttonDeleteSession";
            this.buttonDeleteSession.Size = new System.Drawing.Size(160, 43);
            this.buttonDeleteSession.TabIndex = 4;
            this.buttonDeleteSession.Text = "Delete";
            this.buttonDeleteSession.UseVisualStyleBackColor = false;
            this.buttonDeleteSession.Click += new System.EventHandler(this.ButtonDeleteSession_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.BackColor = System.Drawing.Color.Gray;
            this.buttonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCancel.ForeColor = System.Drawing.Color.White;
            this.buttonCancel.Location = new System.Drawing.Point(787, 468);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(160, 43);
            this.buttonCancel.TabIndex = 5;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = false;
            this.buttonCancel.Click += new System.EventHandler(this.ButtonCancel_Click);
            // 
            // ChatHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1067, 529);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonDeleteSession);
            this.Controls.Add(this.buttonLoadSession);
            this.Controls.Add(this.labelNoSessions);
            this.Controls.Add(this.listViewSessions);
            this.Controls.Add(this.labelTitle);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ChatHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chat History";
            this.Load += new System.EventHandler(this.ChatHistoryForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.ListView listViewSessions;
        private System.Windows.Forms.ColumnHeader columnTitle;
        private System.Windows.Forms.ColumnHeader columnMessages;
        private System.Windows.Forms.ColumnHeader columnCreated;
        private System.Windows.Forms.ColumnHeader columnLastMessage;
        private System.Windows.Forms.Label labelNoSessions;
        private System.Windows.Forms.Button buttonLoadSession;
        private System.Windows.Forms.Button buttonDeleteSession;
        private System.Windows.Forms.Button buttonCancel;
    }
}
