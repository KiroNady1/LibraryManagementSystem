using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace LibraryManagementSystem
{
    public partial class BorrowingForm : Form
    {
        public BorrowingForm() 
        { 
            InitializeComponent(); 
            Load += (s, e) => LoadDropdowns();
            dtpStart.ValueChanged += (s, e) => UpdateDuration();
            dtpEnd.ValueChanged += (s, e) => UpdateDuration();
        }
        private void UpdateDuration()
        {
            if (dtpEnd.Value.Date >= dtpStart.Value.Date)
                txtDuration.Text = (dtpEnd.Value.Date - dtpStart.Value.Date).Days.ToString();
            else
                txtDuration.Text = "Error: Invalid Dates";
        }
        private void LoadDropdowns()
        {
            try
            {
                DbHelper.ExecuteNonQuery(@"IF OBJECT_ID('sp_AddBorrowingTransaction','P') IS NOT NULL DROP PROCEDURE sp_AddBorrowingTransaction;");
                DbHelper.ExecuteNonQuery(@"CREATE PROCEDURE sp_AddBorrowingTransaction @Borrowing_ID INT,@Start_Date DATE,@End_Date DATE,@Is_Returned BIT,@Customer_SSN NVARCHAR(20),@Librarian_ID INT,@Initiated_Date DATE,@Book_ISBN NVARCHAR(20) AS BEGIN INSERT INTO Borrowing(Borrowing_ID,Start_Date,End_Date,Is_Returned,Customer_SSN,Librarian_ID,Initiated_Date) VALUES(@Borrowing_ID,@Start_Date,@End_Date,@Is_Returned,@Customer_SSN,@Librarian_ID,@Initiated_Date); INSERT INTO Borrowing_Books(Borrowing_ID,Book_ISBN) VALUES(@Borrowing_ID,@Book_ISBN); END;");
                cmbCustomer.DataSource = DbHelper.ExecuteTable("SELECT SSN,first_name+' '+last_name AS N FROM Customer"); cmbCustomer.DisplayMember = "N"; cmbCustomer.ValueMember = "SSN";
                cmbLibrarian.DataSource = DbHelper.ExecuteTable("SELECT ID,Name FROM Librarian"); cmbLibrarian.DisplayMember = "Name"; cmbLibrarian.ValueMember = "ID";
                cmbBook.DataSource = DbHelper.ExecuteTable("SELECT ISBN,Title FROM Book"); cmbBook.DisplayMember = "Title"; cmbBook.ValueMember = "ISBN";
                cmbCustomer.SelectedIndex = cmbLibrarian.SelectedIndex = cmbBook.SelectedIndex = -1;
            } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnLoad_Click(object s, EventArgs e) { try { dgvBorrowings.DataSource = DbHelper.ExecuteTable("SELECT b.Borrowing_ID,b.Start_Date,b.End_Date,b.Is_Returned,b.Customer_SSN,b.Librarian_ID,b.Initiated_Date,bb.Book_ISBN FROM Borrowing b LEFT JOIN Borrowing_Books bb ON b.Borrowing_ID=bb.Borrowing_ID"); } catch (SqlException ex) { ErrorHandler.Handle(ex); } }
        private void btnInsert_Click(object s, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date) { ErrorHandler.ShowWarning("End Date cannot be before Start Date."); return; }
            if (cmbCustomer.SelectedValue == null || cmbLibrarian.SelectedValue == null) { ErrorHandler.ShowWarning("Select customer and librarian."); return; }
            string isbn = cmbBook.SelectedValue?.ToString() ?? cmbBook.Text; if (string.IsNullOrEmpty(isbn)) { ErrorHandler.ShowWarning("Select a book."); return; }
            try
            {
                var r = DbHelper.ExecuteScalar("SELECT ISNULL(b.Book_Copies,0)-(SELECT COUNT(*) FROM Borrowing_Books bb JOIN Borrowing br ON bb.Borrowing_ID=br.Borrowing_ID WHERE bb.Book_ISBN=@a AND br.Is_Returned=0) FROM Book b WHERE b.ISBN=@a", new SqlParameter("@a", isbn));
                if (r == null || Convert.ToInt32(r) <= 0) { ErrorHandler.ShowWarning("No copies available."); return; }
                int id = Convert.ToInt32(DbHelper.ExecuteScalar("SELECT ISNULL(MAX(Borrowing_ID),0)+1 FROM Borrowing"));
                using (var c = ConnectionHelper.GetConnection()) { c.Open(); using (var cmd = new SqlCommand("sp_AddBorrowingTransaction", c)) { cmd.CommandType = CommandType.StoredProcedure; cmd.Parameters.AddWithValue("@Borrowing_ID", id); cmd.Parameters.AddWithValue("@Start_Date", dtpStart.Value.Date); cmd.Parameters.AddWithValue("@End_Date", dtpEnd.Value.Date); cmd.Parameters.AddWithValue("@Is_Returned", chkReturned.Checked); cmd.Parameters.AddWithValue("@Customer_SSN", cmbCustomer.SelectedValue); cmd.Parameters.AddWithValue("@Librarian_ID", cmbLibrarian.SelectedValue); cmd.Parameters.AddWithValue("@Initiated_Date", dtpInit.Value.Date); cmd.Parameters.AddWithValue("@Book_ISBN", isbn); cmd.ExecuteNonQuery(); } }
                ErrorHandler.ShowSuccess("Created."); btnLoad_Click(s, e); ClearFields();
            } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnUpdate_Click(object s, EventArgs e)
        {
            if (dtpEnd.Value.Date < dtpStart.Value.Date) { ErrorHandler.ShowWarning("End Date cannot be before Start Date."); return; }
            if (!int.TryParse(txtBorrowingID.Text, out int id)) return;
            try { DbHelper.ExecuteNonQuery("UPDATE Borrowing SET Start_Date=@b,End_Date=@c,Is_Returned=@d,Customer_SSN=@e,Librarian_ID=@f,Initiated_Date=@g WHERE Borrowing_ID=@a", new SqlParameter("@a", id), new SqlParameter("@b", dtpStart.Value.Date), new SqlParameter("@c", dtpEnd.Value.Date), new SqlParameter("@d", chkReturned.Checked), new SqlParameter("@e", cmbCustomer.SelectedValue), new SqlParameter("@f", cmbLibrarian.SelectedValue), new SqlParameter("@g", dtpInit.Value.Date)); DbHelper.ExecuteNonQuery("UPDATE Borrowing_Books SET Book_ISBN=@b WHERE Borrowing_ID=@a", new SqlParameter("@a", id), new SqlParameter("@b", cmbBook.SelectedValue ?? cmbBook.Text)); ErrorHandler.ShowSuccess("Updated."); btnLoad_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnDelete_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtBorrowingID.Text, out int id)) return;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Borrowing_Books WHERE Borrowing_ID=@a", new SqlParameter("@a", id)); DbHelper.ExecuteNonQuery("DELETE FROM Borrowing WHERE Borrowing_ID=@a", new SqlParameter("@a", id)); btnLoad_Click(s, e); ClearFields(); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void dgvBorrowings_CellClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; var r = dgvBorrowings.Rows[e.RowIndex];
            txtBorrowingID.Text = r.Cells["Borrowing_ID"].Value + "";
            if (r.Cells["Start_Date"].Value != System.DBNull.Value) dtpStart.Value = Convert.ToDateTime(r.Cells["Start_Date"].Value);
            if (r.Cells["End_Date"].Value != System.DBNull.Value) dtpEnd.Value = Convert.ToDateTime(r.Cells["End_Date"].Value);
            if (r.Cells["Is_Returned"].Value != System.DBNull.Value) chkReturned.Checked = Convert.ToBoolean(r.Cells["Is_Returned"].Value);
            cmbCustomer.SelectedValue = (r.Cells["Customer_SSN"].Value + "").Trim();
            if (r.Cells["Librarian_ID"].Value != System.DBNull.Value) cmbLibrarian.SelectedValue = r.Cells["Librarian_ID"].Value;
            if (r.Cells["Initiated_Date"].Value != System.DBNull.Value) dtpInit.Value = Convert.ToDateTime(r.Cells["Initiated_Date"].Value);
            string isbn = (r.Cells["Book_ISBN"].Value + "").Trim(); cmbBook.SelectedValue = isbn; if (cmbBook.SelectedValue == null) cmbBook.Text = isbn;
            UpdateDuration();
        }
        private void ClearFields() { txtBorrowingID.Clear(); txtDuration.Clear(); cmbCustomer.SelectedIndex = cmbLibrarian.SelectedIndex = cmbBook.SelectedIndex = -1; cmbBook.Text = ""; chkReturned.Checked = false; dtpStart.Value = dtpEnd.Value = dtpInit.Value = DateTime.Now; }
        private void btnClear_Click(object s, EventArgs e) { ClearFields(); }
        private void btnBack_Click(object s, EventArgs e) { Close(); }
    }
}
