
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace loginSignUp
{
    public partial class Form1 : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\LENOVO\OneDrive\Dokumente\login.mdf;Integrated Security=True;Connect Timeout=30");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void login_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void login_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (login_showPassword.Checked)
            {
                password.PasswordChar = '\0';
            }
            else
            {
                password.PasswordChar = '*';
            }
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            if (username.Text == "" || password.Text=="")
            {
                MessageBox.Show("Please enter both username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
              if(connect.State != ConnectionState.Open)
                {
                    try
                    {
                        connect.Open();
                        String selectData = "SELECT * FROM admin WHERE username=@username AND password_hash=@password";
                        using (SqlCommand cmd = new SqlCommand( selectData , connect))
                        {
                           cmd.Parameters.AddWithValue("@username", username.Text.Trim());
                           cmd.Parameters.AddWithValue("@password", password.Text.Trim());

                           SqlDataAdapter adapter = new SqlDataAdapter(cmd);   
                           DataTable dataTable = new DataTable();
                           adapter.Fill(dataTable);

                           if(dataTable.Rows.Count >= 1)
                            {
                                MessageBox.Show("Login Successfully.", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Form3 welcomeScreen = new Form3(username.Text);  
                                welcomeScreen.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                         }

                    }
                    catch(Exception ex) 
                    {
                         
                    } finally
                    {
                        connect.Close();
                    }
                }
            }
        }
    }
}
