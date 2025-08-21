using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Library
{
    public partial class Student : Form
    {
        public Student()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Add and display
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Insert into Student values (@id,@name,@age,@phone,@email)", con);
            cmd.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@name", textBox2.Text);
            cmd.Parameters.AddWithValue("@age", textBox3.Text);
            cmd.Parameters.AddWithValue("@phone", textBox4.Text);
            cmd.Parameters.AddWithValue("@email", textBox5.Text);

            cmd.ExecuteNonQuery(); 

            con.Close();
            SqlCommand cd = new SqlCommand("Select * from Student", con);
            SqlDataAdapter da = new SqlDataAdapter(cd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";

        }


        private void button5_Click(object sender, EventArgs e)
        {
            //Display
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("Select * from Student", con);
           
          
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Clear
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox5.Text = "";
            textBox4.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Update
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update Student set name =@name,age =@age,phone = @phone,email= @email where id = @id", con);
            cmd.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@name", textBox2.Text);
            cmd.Parameters.AddWithValue("@age", textBox3.Text);
            cmd.Parameters.AddWithValue("@phone", textBox4.Text);
            cmd.Parameters.AddWithValue("@email", textBox5.Text);

            cmd.ExecuteNonQuery();

            con.Close();
            SqlCommand cd = new SqlCommand("Select * from Student", con);
            SqlDataAdapter da = new SqlDataAdapter(cd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Delete
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True");
            con.Open();
            SqlCommand cm = new SqlCommand("Delete Student where id = @id", con);
            cm.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));
            cm.ExecuteNonQuery();
            con.Close ();
            MessageBox.Show("Data deleted");
            SqlCommand cd = new SqlCommand("Select * from Student", con);
            SqlDataAdapter da = new SqlDataAdapter(cd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
