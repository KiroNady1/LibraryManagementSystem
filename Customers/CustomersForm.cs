using System;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace LibraryManagementSystem
{
    public partial class CustomersForm : Form
    {
        public CustomersForm() { InitializeComponent(); }
        private void btnLoad_Click(object s, EventArgs e) { try { dgvCustomers.DataSource = DbHelper.ExecuteTable("SELECT SSN,first_name,last_name,Address FROM Customer"); } catch (SqlException ex) { ErrorHandler.Handle(ex); } }
        private void btnInsert_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSSN.Text)) { ErrorHandler.ShowWarning("SSN required."); return; }
            try { DbHelper.ExecuteNonQuery("INSERT INTO Customer(SSN,first_name,last_name,Address) VALUES(@a,@b,@c,@d)", new SqlParameter("@a", txtSSN.Text.Trim()), new SqlParameter("@b", txtFirst.Text.Trim()), new SqlParameter("@c", txtLast.Text.Trim()), new SqlParameter("@d", txtAddress.Text.Trim())); ErrorHandler.ShowSuccess("Inserted."); btnLoad_Click(s, e); ClearFields(); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnUpdate_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSSN.Text)) return;
            try { DbHelper.ExecuteNonQuery("UPDATE Customer SET first_name=@b,last_name=@c,Address=@d WHERE SSN=@a", new SqlParameter("@a", txtSSN.Text.Trim()), new SqlParameter("@b", txtFirst.Text.Trim()), new SqlParameter("@c", txtLast.Text.Trim()), new SqlParameter("@d", txtAddress.Text.Trim())); ErrorHandler.ShowSuccess("Updated."); btnLoad_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnDelete_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSSN.Text)) return;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Customer_Phone WHERE SSN=@a", new SqlParameter("@a", txtSSN.Text.Trim())); DbHelper.ExecuteNonQuery("DELETE FROM Customer WHERE SSN=@a", new SqlParameter("@a", txtSSN.Text.Trim())); btnLoad_Click(s, e); ClearFields(); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnAddPhone_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSSN.Text) || string.IsNullOrWhiteSpace(txtPhone.Text)) return;
            try { DbHelper.ExecuteNonQuery("INSERT INTO Customer_Phone(SSN,Phone_Number) VALUES(@a,@b)", new SqlParameter("@a", txtSSN.Text.Trim()), new SqlParameter("@b", txtPhone.Text.Trim())); LoadPhones(txtSSN.Text.Trim()); txtPhone.Clear(); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void dgvCustomers_CellClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; var r = dgvCustomers.Rows[e.RowIndex];
            txtSSN.Text = r.Cells["SSN"].Value + ""; txtFirst.Text = r.Cells["first_name"].Value + ""; txtLast.Text = r.Cells["last_name"].Value + ""; txtAddress.Text = r.Cells["Address"].Value + "";
            LoadPhones(txtSSN.Text.Trim());
        }
        private void LoadPhones(string ssn) { try { dgvPhones.DataSource = DbHelper.ExecuteTable("SELECT Phone_Number FROM Customer_Phone WHERE SSN=@a", new SqlParameter("@a", ssn)); } catch (SqlException ex) { ErrorHandler.Handle(ex); } }
        private void ClearFields() { txtSSN.Clear(); txtFirst.Clear(); txtLast.Clear(); txtAddress.Clear(); txtPhone.Clear(); }
        private void btnClear_Click(object s, EventArgs e) { ClearFields(); }
        private void btnBack_Click(object s, EventArgs e) { Close(); }
    }
}
