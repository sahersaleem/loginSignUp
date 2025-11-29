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
    public partial class Form2 : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\LENOVO\OneDrive\Dokumente\login.mdf;Integrated Security=True;Connect Timeout=30");
        public Form2()
        {
            InitializeComponent();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void signup_login_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void signup_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void signup_btn_Click(object sender, EventArgs e)
        {
            if(signup_email_box.Text == "" || signup_username_box.Text == "" || signup_password_box.Text == "")
            {
                MessageBox.Show("Please fill all the fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else
            {
                if (connect.State != ConnectionState.Open)
                {
                    try
                    {
                        connect.Open();

                        String checkUserName = "SELECT * FROM admin WHERE username = '" + signup_username_box.Text.Trim() + "'";

                        using (SqlCommand checkUser = new SqlCommand(checkUserName, connect))
                        {

                            SqlDataAdapter adapter = new SqlDataAdapter(checkUser);

                            DataTable datatable = new DataTable();

                            adapter.Fill(datatable);

                            if (datatable.Rows.Count >= 1)
                            {
                                MessageBox.Show(signup_username_box.Text.Trim() + "already exist", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                String insertData = "INSERT INTO admin(email , username , password_hash ,created_at)" + "Values(@email , @username , @password_hash , @created_at )";

                                DateTime date = DateTime.Today;

                                using (SqlCommand cmd = new SqlCommand(insertData, connect))
                                {
                                    cmd.Parameters.AddWithValue("@email", signup_email_box.Text.Trim());
                                    cmd.Parameters.AddWithValue("@username", signup_username_box.Text.Trim());
                                    cmd.Parameters.AddWithValue("@password_hash", signup_password_box.Text.Trim());
                                    cmd.Parameters.AddWithValue("@created_at", date);
                                    cmd.ExecuteNonQuery();

                                    MessageBox.Show("Registered Successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    //To Switch the form

                                    Form1 login = new Form1();
                                    login.Show();
                                    this.Hide();
                                }

                            }

                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error Connecting Database:" + ex.Message);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }

        }

        private void signup_username_box_TextChanged(object sender, EventArgs e)
        {

        }

        private void signup_showPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (signup_showPassword.Checked)
            {
                signup_password_box.PasswordChar = '\0';
            }
            else 
            {
                signup_password_box.PasswordChar = '*';
            }
        }
    }

}
