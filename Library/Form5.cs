using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Borrow : Form
    {
        public Borrow()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //Display
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True");
            SqlCommand cd = new SqlCommand("Select * from Borrow", con);


            SqlDataAdapter da = new SqlDataAdapter(cd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Add
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Insert into Borrow values (@id,@sname,@book,@dateborrow,@datereturn)", con);
            cmd.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@sname", textBox2.Text);
            cmd.Parameters.AddWithValue("@book", textBox3.Text);
            cmd.Parameters.AddWithValue("@dateborrow", DateTime.Parse (textBox5.Text));
            cmd.Parameters.AddWithValue("@datereturn", DateTime.Parse(textBox4.Text));

            cmd.ExecuteNonQuery();

            con.Close();
            SqlCommand cd = new SqlCommand("Select * from Borrow", con);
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

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=ASUSps;Initial Catalog=Library;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Update Borrow set id=@id,s_name=@sname,book=@book,dateBorrow=@dateborrow,dateReturn=@datereturn", con);
            cmd.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@sname", textBox2.Text);
            cmd.Parameters.AddWithValue("@book", textBox3.Text);
            cmd.Parameters.AddWithValue("@dateborrow", DateTime.Parse(textBox5.Text));
            cmd.Parameters.AddWithValue("@datereturn", DateTime.Parse(textBox4.Text));


            cmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Message updated");

            SqlCommand cd = new SqlCommand("Select * from Borrow", con);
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

        
    }
}
