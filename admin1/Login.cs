using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace admin1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lblusername_Click(object sender, EventArgs e)
        {

        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (txtusername.Text == "admin" && txtpassword.Text == "password")
            {
                MessageBox.Show("Login successful!");
                // Proceed to the next form or functionality
                Dashboard form1 = new Dashboard();
                form1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        private void btnregister_Click(object sender, EventArgs e)
        {

        }

        private void btnadmin_Click(object sender, EventArgs e)
        {

        }

        private void btnmember_Click(object sender, EventArgs e)
        {

        }

        private void btnlibrarian_Click(object sender, EventArgs e)
        {

        }
    }
}
