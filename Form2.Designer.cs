namespace loginSignUp
{
    partial class Form2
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
            panel3 = new Panel();
            label6 = new Label();
            panel5 = new Panel();
            signup_close = new Label();
            signup_email_box = new TextBox();
            signup_email = new Label();
            signup_login = new Label();
            label4 = new Label();
            signup_showPassword = new CheckBox();
            Signup_btn = new Button();
            signup_password_box = new TextBox();
            signup_password = new Label();
            signup_username_box = new TextBox();
            signup_username = new Label();
            label1 = new Label();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkMagenta;
            panel3.Controls.Add(label6);
            panel3.Location = new Point(-1, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(326, 420);
            panel3.TabIndex = 1;
            panel3.Paint += panel3_Paint;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Trebuchet MS", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(40, 152);
            label6.Name = "label6";
            label6.Size = new Size(214, 46);
            label6.TabIndex = 9;
            label6.Text = "Data Squad";
            label6.Click += label6_Click;
            // 
            // panel5
            // 
            panel5.Controls.Add(signup_close);
            panel5.Controls.Add(signup_email_box);
            panel5.Controls.Add(signup_email);
            panel5.Controls.Add(signup_login);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(signup_showPassword);
            panel5.Controls.Add(Signup_btn);
            panel5.Controls.Add(signup_password_box);
            panel5.Controls.Add(signup_password);
            panel5.Controls.Add(signup_username_box);
            panel5.Controls.Add(signup_username);
            panel5.Controls.Add(label1);
            panel5.Location = new Point(320, 0);
            panel5.Name = "panel5";
            panel5.Size = new Size(383, 420);
            panel5.TabIndex = 3;
            panel5.Paint += panel5_Paint;
            // 
            // signup_close
            // 
            signup_close.AutoSize = true;
            signup_close.Cursor = Cursors.Hand;
            signup_close.Font = new Font("Trebuchet MS", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signup_close.Location = new Point(349, 9);
            signup_close.Name = "signup_close";
            signup_close.Size = new Size(19, 23);
            signup_close.TabIndex = 11;
            signup_close.Text = "X";
            signup_close.Click += signup_close_Click;
            // 
            // signup_email_box
            // 
            signup_email_box.BackColor = Color.White;
            signup_email_box.BorderStyle = BorderStyle.FixedSingle;
            signup_email_box.Location = new Point(44, 201);
            signup_email_box.Name = "signup_email_box";
            signup_email_box.Size = new Size(282, 27);
            signup_email_box.TabIndex = 10;
            signup_email_box.TextChanged += textBox1_TextChanged;
            // 
            // signup_email
            // 
            signup_email.AutoSize = true;
            signup_email.Font = new Font("Rockwell", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signup_email.Location = new Point(44, 176);
            signup_email.Name = "signup_email";
            signup_email.Size = new Size(69, 22);
            signup_email.TabIndex = 9;
            signup_email.Text = "Email:";
            signup_email.Click += label7_Click;
            // 
            // signup_login
            // 
            signup_login.AutoSize = true;
            signup_login.Font = new Font("Trebuchet MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            signup_login.Location = new Point(222, 391);
            signup_login.Name = "signup_login";
            signup_login.Size = new Size(46, 20);
            signup_login.TabIndex = 8;
            signup_login.Text = "Login";
            signup_login.Click += signup_login_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 391);
            label4.Name = "label4";
            label4.Size = new Size(178, 20);
            label4.TabIndex = 7;
            label4.Text = "Already have an account?";
            // 
            // signup_showPassword
            // 
            signup_showPassword.AutoSize = true;
            signup_showPassword.Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signup_showPassword.Location = new Point(207, 305);
            signup_showPassword.Name = "signup_showPassword";
            signup_showPassword.Size = new Size(130, 24);
            signup_showPassword.TabIndex = 6;
            signup_showPassword.Text = "Show Password";
            signup_showPassword.UseVisualStyleBackColor = true;
            signup_showPassword.CheckedChanged += signup_showPassword_CheckedChanged;
            // 
            // Signup_btn
            // 
            Signup_btn.BackColor = Color.Purple;
            Signup_btn.Cursor = Cursors.Hand;
            Signup_btn.Font = new Font("Segoe UI Emoji", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Signup_btn.ForeColor = SystemColors.ButtonFace;
            Signup_btn.Location = new Point(44, 332);
            Signup_btn.Name = "Signup_btn";
            Signup_btn.Size = new Size(108, 45);
            Signup_btn.TabIndex = 5;
            Signup_btn.Text = "SIgnUp";
            Signup_btn.UseVisualStyleBackColor = false;
            Signup_btn.Click += signup_btn_Click;
            // 
            // signup_password_box
            // 
            signup_password_box.BackColor = Color.White;
            signup_password_box.BorderStyle = BorderStyle.FixedSingle;
            signup_password_box.Location = new Point(44, 272);
            signup_password_box.Name = "signup_password_box";
            signup_password_box.PasswordChar = '*';
            signup_password_box.Size = new Size(282, 27);
            signup_password_box.TabIndex = 4;
            // 
            // signup_password
            // 
            signup_password.AutoSize = true;
            signup_password.Font = new Font("Rockwell", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signup_password.Location = new Point(44, 247);
            signup_password.Name = "signup_password";
            signup_password.Size = new Size(103, 22);
            signup_password.TabIndex = 3;
            signup_password.Text = "Password:";
            signup_password.Click += label3_Click;
            // 
            // signup_username_box
            // 
            signup_username_box.BackColor = Color.White;
            signup_username_box.BorderStyle = BorderStyle.FixedSingle;
            signup_username_box.Location = new Point(44, 132);
            signup_username_box.Name = "signup_username_box";
            signup_username_box.Size = new Size(282, 27);
            signup_username_box.TabIndex = 2;
            signup_username_box.TextChanged += signup_username_box_TextChanged;
            // 
            // signup_username
            // 
            signup_username.AutoSize = true;
            signup_username.Font = new Font("Rockwell", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signup_username.Location = new Point(44, 107);
            signup_username.Name = "signup_username";
            signup_username.Size = new Size(108, 22);
            signup_username.TabIndex = 1;
            signup_username.Text = "Username:";
            signup_username.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(58, 31);
            label1.Name = "label1";
            label1.Size = new Size(246, 49);
            label1.TabIndex = 0;
            label1.Text = "Get Started!";
            label1.Click += label1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 420);
            Controls.Add(panel5);
            Controls.Add(panel3);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private Label label6;
        private Panel panel5;
        public Label signup_login;
        public Label label4;
        private CheckBox signup_showPassword;
        private Button Signup_btn;
        private TextBox signup_password_box;
        private Label signup_password;
        private TextBox signup_username_box;
        private Label signup_username;
        private Label label1;
        private TextBox signup_email_box;
        private Label signup_email;
        private Label signup_close;
    }
}