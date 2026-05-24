using System;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace LibraryManagementSystem
{
    public partial class LibrariansForm : Form
    {
        public LibrariansForm() { InitializeComponent(); }
        private void btnLoadLib_Click(object s, EventArgs e) { try { dgvLibrarians.DataSource = DbHelper.ExecuteTable("SELECT ID,Name,Shift FROM Librarian"); } catch (SqlException ex) { ErrorHandler.Handle(ex); } }
        private void btnInsertLib_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id)) { ErrorHandler.ShowWarning("Valid ID required."); return; }
            if (cmbShift.SelectedItem == null) { ErrorHandler.ShowWarning("Select a shift."); return; }
            try { DbHelper.ExecuteNonQuery("INSERT INTO Librarian(ID,Name,Shift) VALUES(@a,@b,@c)", new SqlParameter("@a", id), new SqlParameter("@b", txtName.Text.Trim()), new SqlParameter("@c", cmbShift.SelectedItem.ToString())); ErrorHandler.ShowSuccess("Inserted."); btnLoadLib_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnUpdateLib_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id)) return;
            if (cmbShift.SelectedItem == null) { ErrorHandler.ShowWarning("Select a shift."); return; }
            try { DbHelper.ExecuteNonQuery("UPDATE Librarian SET Name=@b,Shift=@c WHERE ID=@a", new SqlParameter("@a", id), new SqlParameter("@b", txtName.Text.Trim()), new SqlParameter("@c", cmbShift.SelectedItem.ToString())); ErrorHandler.ShowSuccess("Updated."); btnLoadLib_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnDeleteLib_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtID.Text, out int id)) return;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Librarian WHERE ID=@a", new SqlParameter("@a", id)); btnLoadLib_Click(s, e); btnLoadTr_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void dgvLibrarians_CellClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; var r = dgvLibrarians.Rows[e.RowIndex];
            txtID.Text = r.Cells["ID"].Value + ""; txtName.Text = r.Cells["Name"].Value + ""; cmbShift.SelectedItem = r.Cells["Shift"].Value + "";
            txtTrLibID.Text = txtID.Text; btnLoadTr_Click(s, null);
        }
        private void btnLoadTr_Click(object s, EventArgs e) { try { dgvTrainees.DataSource = DbHelper.ExecuteTable("SELECT Librarian_ID,Name,Age FROM Trainee"); } catch (SqlException ex) { ErrorHandler.Handle(ex); } }
        private void btnInsertTr_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtTrLibID.Text, out int id)) return;
            try { DbHelper.ExecuteNonQuery("INSERT INTO Trainee(Librarian_ID,Name,Age) VALUES(@a,@b,@c)", new SqlParameter("@a", id), new SqlParameter("@b", txtTrName.Text.Trim()), new SqlParameter("@c", (int)numTrAge.Value)); ErrorHandler.ShowSuccess("Inserted."); btnLoadTr_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnDeleteTr_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtTrLibID.Text, out int id)) return;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Trainee WHERE Librarian_ID=@a", new SqlParameter("@a", id)); btnLoadTr_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnBack_Click(object s, EventArgs e) { Close(); }
    }
}
