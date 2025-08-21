using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        


        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            panel1.BackColor = Color.FromArgb(100,0,0,0);
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            panel1.BringToFront();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel2.BringToFront();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            panel2.BackColor = Color.FromArgb(100, 0, 0, 0);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(textBox5.Text == "" || textBox4.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Please fill all the fields ");
            }
            else
            {

            }
            

        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True"); // Making a database connection
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_login", con);
            cmd.Parameters.Add("@username", SqlDbType.NVarChar).Value = textBox1.Text;
            cmd.Parameters.Add("@password", SqlDbType.NVarChar).Value = textBox2.Text;


            

             if (comboBox1.SelectedIndex  == 1 && textBox1.Text == "Admin"  && textBox2.Text == "12345")
            {
               
                 Dashboard d= new Dashboard();
                 d.Show();
                 this.Hide();
                
            }
            else
            {
                MessageBox.Show("Invalid username or password");
                comboBox1.Text = "";
                textBox1.Text = "";
                textBox2.Text = "";
            }
            con.Close();
        }

        
    }
}
