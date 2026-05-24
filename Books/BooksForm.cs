using System;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace LibraryManagementSystem
{
    public partial class BooksForm : Form
    {
        public BooksForm() { InitializeComponent(); Load += (s, e) => { try { cmbAgency.DisplayMember = "Name"; cmbAgency.ValueMember = "Agency_ID"; cmbAgency.DataSource = DbHelper.ExecuteTable("SELECT Agency_ID, Name FROM Publish_Agency"); } catch (SqlException ex) { ErrorHandler.Handle(ex); } }; }
        private void btnLoad_Click(object s, EventArgs e) 
        { 
            try 
            { 
                dgvBooks.DataSource = DbHelper.ExecuteTable("SELECT b.ISBN,b.Title,b.Genre,b.Author,b.Price,b.Book_Copies,b.Agency_ID,p.Name AS AgencyName FROM Book b LEFT JOIN Publish_Agency p ON b.Agency_ID=p.Agency_ID"); 
                if (dgvBooks.Columns.Count > 0)
                {
                    dgvBooks.Columns["Author"].FillWeight = 150;
                    dgvBooks.Columns["AgencyName"].FillWeight = 150;
                    dgvBooks.Columns["Title"].FillWeight = 150;
                    dgvBooks.Columns["Price"].FillWeight = 60;
                    dgvBooks.Columns["Book_Copies"].FillWeight = 60;
                    dgvBooks.Columns["Agency_ID"].FillWeight = 60;
                    dgvBooks.Columns["ISBN"].FillWeight = 70;
                }
            } 
            catch (SqlException ex) { ErrorHandler.Handle(ex); } 
        }
        private void btnInsert_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text)) { ErrorHandler.ShowWarning("ISBN required."); return; }
            try
            {
                DbHelper.ExecuteNonQuery("INSERT INTO Book(ISBN,Title,Genre,Author,Price,Book_Copies,Agency_ID) VALUES(@a,@b,@c,@d,@e,@f,@g)",
                    new SqlParameter("@a", txtISBN.Text.Trim()), new SqlParameter("@b", txtTitle.Text.Trim()), new SqlParameter("@c", txtGenre.Text.Trim()),
                    new SqlParameter("@d", txtAuthor.Text.Trim()), new SqlParameter("@e", decimal.Parse(txtPrice.Text)), new SqlParameter("@f", int.Parse(txtCopies.Text)), new SqlParameter("@g", cmbAgency.SelectedValue));
                ErrorHandler.ShowSuccess("Inserted."); btnLoad_Click(s, e); ClearFields();
            } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnUpdate_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text)) { ErrorHandler.ShowWarning("Select a book."); return; }
            try
            {
                DbHelper.ExecuteNonQuery("UPDATE Book SET Title=@b,Genre=@c,Author=@d,Price=@e,Book_Copies=@f,Agency_ID=@g WHERE ISBN=@a",
                    new SqlParameter("@a", txtISBN.Text.Trim()), new SqlParameter("@b", txtTitle.Text.Trim()), new SqlParameter("@c", txtGenre.Text.Trim()),
                    new SqlParameter("@d", txtAuthor.Text.Trim()), new SqlParameter("@e", decimal.Parse(txtPrice.Text)), new SqlParameter("@f", int.Parse(txtCopies.Text)), new SqlParameter("@g", cmbAgency.SelectedValue));
                ErrorHandler.ShowSuccess("Updated."); btnLoad_Click(s, e);
            } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnDelete_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtISBN.Text)) return;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Book WHERE ISBN=@a", new SqlParameter("@a", txtISBN.Text.Trim())); btnLoad_Click(s, e); ClearFields(); }
            catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void dgvBooks_CellClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvBooks.Rows[e.RowIndex];
            txtISBN.Text = r.Cells["ISBN"].Value + ""; txtTitle.Text = r.Cells["Title"].Value + ""; txtGenre.Text = r.Cells["Genre"].Value + "";
            txtAuthor.Text = r.Cells["Author"].Value + ""; txtPrice.Text = r.Cells["Price"].Value + ""; txtCopies.Text = r.Cells["Book_Copies"].Value + "";
            if (r.Cells["Agency_ID"].Value != System.DBNull.Value) cmbAgency.SelectedValue = r.Cells["Agency_ID"].Value;
        }
        private void ClearFields() { txtISBN.Clear(); txtTitle.Clear(); txtGenre.Clear(); txtAuthor.Clear(); txtPrice.Clear(); txtCopies.Clear(); }
        private void btnClear_Click(object s, EventArgs e) { ClearFields(); }
        private void btnBack_Click(object s, EventArgs e) { Close(); }
    }
}
