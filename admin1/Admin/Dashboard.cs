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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Delete_Book Delete_Book = new Delete_Book();
            Delete_Book.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            addbook addbookForm = new addbook();                             
            addbookForm.Show();
        }
        
        private void btnupdatebook_Click(object sender, EventArgs e)
        {
            updatebook updatebook = new updatebook();
            updatebook.ShowDialog();
        }

        private void btnmanagecategories_Click(object sender, EventArgs e)
        {
            Manage_Book_Categories Manage_Book_Categories = new Manage_Book_Categories();
            Manage_Book_Categories.ShowDialog();
        }
    }
}
