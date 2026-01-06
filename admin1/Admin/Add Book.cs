using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace admin1
{
    public partial class addbook : Form
    {
        public addbook()
        {
            InitializeComponent();
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            updatebook UPDATE = new updatebook();
            UPDATE.ShowDialog();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Close();
            Dashboard frm = new Dashboard();
            frm.Show();  
            
        }

        private void lblbooktitle_Click(object sender, EventArgs e)
        {

        }
    }
}
