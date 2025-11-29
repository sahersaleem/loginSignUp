namespace loginSignUp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            panel5 = new Panel();
            login_showPassword = new CheckBox();
            password = new TextBox();
            login_password = new Label();
            username = new TextBox();
            login_username = new Label();
            label1 = new Label();
            panel3 = new Panel();
            label6 = new Label();
            login_close = new Label();
            label4 = new Label();
            login_regs = new Label();
            login_btn = new Button();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 125);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(682, 401);
            panel2.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.Controls.Add(login_regs);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(login_showPassword);
            panel5.Controls.Add(login_btn);
            panel5.Controls.Add(password);
            panel5.Controls.Add(login_password);
            panel5.Controls.Add(username);
            panel5.Controls.Add(login_username);
            panel5.Controls.Add(label1);
            panel5.Location = new Point(318, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(397, 401);
            panel5.TabIndex = 2;
            panel5.Paint += panel5_Paint;
            // 
            // login_showPassword
            // 
            login_showPassword.AutoSize = true;
            login_showPassword.Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_showPassword.Location = new Point(196, 266);
            login_showPassword.Name = "login_showPassword";
            login_showPassword.Size = new Size(130, 24);
            login_showPassword.TabIndex = 6;
            login_showPassword.Text = "Show Password";
            login_showPassword.UseVisualStyleBackColor = true;
            login_showPassword.CheckedChanged += login_showPassword_CheckedChanged;
            // 
            // password
            // 
            password.BackColor = Color.White;
            password.BorderStyle = BorderStyle.FixedSingle;
            password.Location = new Point(44, 223);
            password.Name = "password";
            password.PasswordChar = '*';
            password.Size = new Size(282, 27);
            password.TabIndex = 4;
            // 
            // login_password
            // 
            login_password.AutoSize = true;
            login_password.Font = new Font("Rockwell", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_password.Location = new Point(44, 198);
            login_password.Name = "login_password";
            login_password.Size = new Size(103, 22);
            login_password.TabIndex = 3;
            login_password.Text = "Password:";
            // 
            // username
            // 
            username.BackColor = Color.White;
            username.BorderStyle = BorderStyle.FixedSingle;
            username.Location = new Point(44, 143);
            username.Name = "username";
            username.Size = new Size(282, 27);
            username.TabIndex = 2;
            // 
            // login_username
            // 
            login_username.AutoSize = true;
            login_username.Font = new Font("Rockwell", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_username.Location = new Point(44, 118);
            login_username.Name = "login_username";
            login_username.Size = new Size(108, 22);
            login_username.TabIndex = 1;
            login_username.Text = "Username:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 34);
            label1.Name = "label1";
            label1.Size = new Size(295, 49);
            label1.TabIndex = 0;
            label1.Text = "Welcome Back!";
            label1.Click += label1_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkMagenta;
            panel3.Controls.Add(label6);
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(322, 401);
            panel3.TabIndex = 0;
            panel3.Paint += panel3_Paint;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Trebuchet MS", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(36, 174);
            label6.Name = "label6";
            label6.Size = new Size(214, 46);
            label6.TabIndex = 9;
            label6.Text = "Data Squad";
            label6.Click += label6_Click;
            // 
            // login_close
            // 
            login_close.AutoSize = true;
            login_close.Cursor = Cursors.Hand;
            login_close.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_close.Location = new Point(684, 9);
            login_close.Name = "login_close";
            login_close.Size = new Size(19, 23);
            login_close.TabIndex = 9;
            login_close.Text = "X";
            login_close.Click += login_close_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(56, 374);
            label4.Name = "label4";
            label4.Size = new Size(163, 20);
            label4.TabIndex = 7;
            label4.Text = "Don't have an account?";
            // 
            // login_regs
            // 
            login_regs.AutoSize = true;
            login_regs.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login_regs.Location = new Point(213, 374);
            login_regs.Name = "login_regs";
            login_regs.Size = new Size(104, 20);
            login_regs.TabIndex = 8;
            login_regs.Text = "Register here";
            login_regs.Click += label5_Click;
            // 
            // login_btn
            // 
            login_btn.BackColor = Color.Purple;
            login_btn.Cursor = Cursors.Hand;
            login_btn.Font = new Font("Segoe UI Emoji", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_btn.ForeColor = SystemColors.ButtonFace;
            login_btn.Location = new Point(44, 296);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(123, 50);
            login_btn.TabIndex = 5;
            login_btn.Text = "Login";
            login_btn.UseVisualStyleBackColor = false;
            login_btn.Click += login_btn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 403);
            Controls.Add(login_close);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel2.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel5;
        private Label label1;
        private TextBox username;
        private Label login_username;
        private TextBox password;
        private Label login_password;
        private CheckBox login_showPassword;
        private Label label6;
        private Label login_close;
        public Label login_regs;
        public Label label4;
        private Button login_btn;
    }
}
