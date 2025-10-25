namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxRoomId = new System.Windows.Forms.TextBox();
            this.buttonCreateRoom = new System.Windows.Forms.Button();
            this.buttonJoinRoom = new System.Windows.Forms.Button();
            this.buttonLeaveRoom = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.messagesListBox = new System.Windows.Forms.ListBox();
            this.textMessageBox = new System.Windows.Forms.TextBox();
            this.participantsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // textBoxRoomId
            // 
            this.textBoxRoomId.Location = new System.Drawing.Point(12, 350);
            this.textBoxRoomId.Name = "textBoxRoomId";
            this.textBoxRoomId.Size = new System.Drawing.Size(157, 20);
            this.textBoxRoomId.TabIndex = 0;
            // 
            // buttonCreateRoom
            // 
            this.buttonCreateRoom.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.buttonCreateRoom.BackColor = System.Drawing.Color.IndianRed;
            this.buttonCreateRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCreateRoom.ForeColor = System.Drawing.Color.White;
            this.buttonCreateRoom.Location = new System.Drawing.Point(207, 376);
            this.buttonCreateRoom.Name = "buttonCreateRoom";
            this.buttonCreateRoom.Size = new System.Drawing.Size(88, 30);
            this.buttonCreateRoom.TabIndex = 1;
            this.buttonCreateRoom.Text = "create";
            this.buttonCreateRoom.UseVisualStyleBackColor = false;
            this.buttonCreateRoom.Click += new System.EventHandler(this.buttonCreateRoom_Click);
            // 
            // buttonJoinRoom
            // 
            this.buttonJoinRoom.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.buttonJoinRoom.BackColor = System.Drawing.Color.IndianRed;
            this.buttonJoinRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonJoinRoom.ForeColor = System.Drawing.Color.White;
            this.buttonJoinRoom.Location = new System.Drawing.Point(38, 376);
            this.buttonJoinRoom.Name = "buttonJoinRoom";
            this.buttonJoinRoom.Size = new System.Drawing.Size(88, 30);
            this.buttonJoinRoom.TabIndex = 2;
            this.buttonJoinRoom.Text = "join";
            this.buttonJoinRoom.UseVisualStyleBackColor = false;
            this.buttonJoinRoom.Click += new System.EventHandler(this.buttonJoinRoom_Click);
            // 
            // buttonLeaveRoom
            // 
            this.buttonLeaveRoom.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.buttonLeaveRoom.BackColor = System.Drawing.Color.IndianRed;
            this.buttonLeaveRoom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonLeaveRoom.ForeColor = System.Drawing.Color.White;
            this.buttonLeaveRoom.Location = new System.Drawing.Point(356, 376);
            this.buttonLeaveRoom.Name = "buttonLeaveRoom";
            this.buttonLeaveRoom.Size = new System.Drawing.Size(88, 30);
            this.buttonLeaveRoom.TabIndex = 3;
            this.buttonLeaveRoom.Text = "leave";
            this.buttonLeaveRoom.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(204, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 13);
            this.label1.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.button1.BackColor = System.Drawing.Color.IndianRed;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(608, 376);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 30);
            this.button1.TabIndex = 6;
            this.button1.Text = "chat";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // messagesListBox
            // 
            this.messagesListBox.FormattingEnabled = true;
            this.messagesListBox.Location = new System.Drawing.Point(559, 10);
            this.messagesListBox.Name = "messagesListBox";
            this.messagesListBox.Size = new System.Drawing.Size(168, 251);
            this.messagesListBox.TabIndex = 7;
            // 
            // textMessageBox
            // 
            this.textMessageBox.Location = new System.Drawing.Point(594, 335);
            this.textMessageBox.Name = "textMessageBox";
            this.textMessageBox.Size = new System.Drawing.Size(133, 20);
            this.textMessageBox.TabIndex = 8;
            // 
            // participantsPanel
            // 
            this.participantsPanel.Location = new System.Drawing.Point(75, 298);
            this.participantsPanel.Name = "participantsPanel";
            this.participantsPanel.Size = new System.Drawing.Size(194, 10);
            this.participantsPanel.TabIndex = 4;
            this.participantsPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.participantsPanel_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(36, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(449, 240);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.textMessageBox);
            this.Controls.Add(this.messagesListBox);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.participantsPanel);
            this.Controls.Add(this.buttonLeaveRoom);
            this.Controls.Add(this.buttonJoinRoom);
            this.Controls.Add(this.buttonCreateRoom);
            this.Controls.Add(this.textBoxRoomId);
            this.Name = "Form1";
            this.Text = "Room Serivce";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxRoomId;
        private System.Windows.Forms.Button buttonCreateRoom;
        private System.Windows.Forms.Button buttonJoinRoom;
        private System.Windows.Forms.Button buttonLeaveRoom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ListBox messagesListBox;
        private System.Windows.Forms.TextBox textMessageBox;
        private System.Windows.Forms.FlowLayoutPanel participantsPanel;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

