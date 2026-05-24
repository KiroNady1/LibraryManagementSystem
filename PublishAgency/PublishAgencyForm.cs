using System;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace LibraryManagementSystem
{
    public partial class PublishAgencyForm : Form
    {
        public PublishAgencyForm() { InitializeComponent(); }
        private void btnLoad_Click(object s, EventArgs e) { try { dgvAgencies.DataSource = DbHelper.ExecuteTable("SELECT Agency_ID,Name,Year_Established,Address FROM Publish_Agency"); } catch (SqlException ex) { ErrorHandler.Handle(ex); } }
        private void btnInsert_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtAgencyID.Text, out int id)) { ErrorHandler.ShowWarning("Valid ID required."); return; }
            try { int? yr = null; if (int.TryParse(txtYear.Text, out int y)) yr = y; DbHelper.ExecuteNonQuery("INSERT INTO Publish_Agency(Agency_ID,Name,Year_Established,Address) VALUES(@a,@b,@c,@d)", new SqlParameter("@a", id), new SqlParameter("@b", txtName.Text.Trim()), new SqlParameter("@c", (object)yr ?? DBNull.Value), new SqlParameter("@d", txtAddress.Text.Trim())); ErrorHandler.ShowSuccess("Inserted."); btnLoad_Click(s, e); ClearFields(); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnUpdate_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtAgencyID.Text, out int id)) return;
            try { int? yr = null; if (int.TryParse(txtYear.Text, out int y)) yr = y; DbHelper.ExecuteNonQuery("UPDATE Publish_Agency SET Name=@b,Year_Established=@c,Address=@d WHERE Agency_ID=@a", new SqlParameter("@a", id), new SqlParameter("@b", txtName.Text.Trim()), new SqlParameter("@c", (object)yr ?? DBNull.Value), new SqlParameter("@d", txtAddress.Text.Trim())); ErrorHandler.ShowSuccess("Updated."); btnLoad_Click(s, e); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void btnDelete_Click(object s, EventArgs e)
        {
            if (!int.TryParse(txtAgencyID.Text, out int id)) return;
            if (MessageBox.Show("Delete?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { DbHelper.ExecuteNonQuery("DELETE FROM Publish_Agency WHERE Agency_ID=@a", new SqlParameter("@a", id)); btnLoad_Click(s, e); ClearFields(); } catch (SqlException ex) { ErrorHandler.Handle(ex); }
        }
        private void dgvAgencies_CellClick(object s, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; var r = dgvAgencies.Rows[e.RowIndex];
            txtAgencyID.Text = r.Cells["Agency_ID"].Value + ""; txtName.Text = r.Cells["Name"].Value + ""; txtYear.Text = r.Cells["Year_Established"].Value + ""; txtAddress.Text = r.Cells["Address"].Value + "";
        }
        private void ClearFields() { txtAgencyID.Clear(); txtName.Clear(); txtYear.Clear(); txtAddress.Clear(); }
        private void btnClear_Click(object s, EventArgs e) { ClearFields(); }
        private void btnBack_Click(object s, EventArgs e) { Close(); }
    }
}
