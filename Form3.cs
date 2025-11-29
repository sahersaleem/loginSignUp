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
    public partial class Form3 : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\LENOVO\OneDrive\Dokumente\login.mdf;Integrated Security=True;Connect Timeout=30");
        string u;
        public Form3(string username)
        {
            InitializeComponent();
            label1.Text = "Welcome, " + username + "!";
            dataGridView1.Hide();

            this.u = username;


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (connect.State != ConnectionState.Open)
            {
                try
                {
                    connect.Open();
                    string checkUserName = "SELECT * FROM admin";
                    using (SqlCommand checkUser = new SqlCommand(checkUserName, connect))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(checkUser);
                        DataTable datatable = new DataTable();
                        adapter.Fill(datatable);
                        dataGridView1.Show();
                        dataGridView1.DataSource = datatable;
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

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
