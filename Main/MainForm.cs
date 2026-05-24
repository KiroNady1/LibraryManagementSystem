using System;
using System.Windows.Forms;
namespace LibraryManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm() { InitializeComponent(); }
        private void btnCustomers_Click(object s, EventArgs e) { Hide(); new CustomersForm().ShowDialog(); Show(); }
        private void btnBooks_Click(object s, EventArgs e) { Hide(); new BooksForm().ShowDialog(); Show(); }
        private void btnLibrarians_Click(object s, EventArgs e) { Hide(); new LibrariansForm().ShowDialog(); Show(); }
        private void btnBorrowing_Click(object s, EventArgs e) { Hide(); new BorrowingForm().ShowDialog(); Show(); }
        private void btnPublishAgency_Click(object s, EventArgs e) { Hide(); new PublishAgencyForm().ShowDialog(); Show(); }
    }
}
