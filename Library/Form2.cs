using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student SInfo = new Student();
            SInfo.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Book BInfo = new Book();
            BInfo.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Borrow BoInfo = new Borrow();
            BoInfo.Show();
        }
    }
}
