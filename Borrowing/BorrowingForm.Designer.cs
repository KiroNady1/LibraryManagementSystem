namespace LibraryManagementSystem
{
    partial class BorrowingForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            this.txtBorrowingID = new System.Windows.Forms.TextBox();
            this.dtpStart = new System.Windows.Forms.DateTimePicker(); this.dtpEnd = new System.Windows.Forms.DateTimePicker(); this.dtpInit = new System.Windows.Forms.DateTimePicker();
            this.chkReturned = new System.Windows.Forms.CheckBox();
            this.cmbCustomer = new System.Windows.Forms.ComboBox(); this.cmbLibrarian = new System.Windows.Forms.ComboBox(); this.cmbBook = new System.Windows.Forms.ComboBox();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button(); this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button(); this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button(); this.btnBack = new System.Windows.Forms.Button();
            this.dgvBorrowings = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            var pnlBack = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Top, Height = 45, Margin = new System.Windows.Forms.Padding(0) };
            this.btnBack.Text = "Back"; this.btnBack.Size = new System.Drawing.Size(120, 40); this.btnBack.Location = new System.Drawing.Point(0, 0); this.btnBack.Click += btnBack_Click;
            pnlBack.Controls.Add(btnBack);

            var tlp = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 350, RowCount = 9, ColumnCount = 3, Margin = new System.Windows.Forms.Padding(0), Padding = new System.Windows.Forms.Padding(0) };
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35f));
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65f));
            for(int i=0; i<9; i++) tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11f));
            
            string[] lbls = { "Borrow ID:", "Start Date:", "End Date:", "Duration:", "Status:", "Customer:", "Librarian:", "Init Date:", "Book:" };
            System.Windows.Forms.Control[] ctrls = { txtBorrowingID, dtpStart, dtpEnd, txtDuration, chkReturned, cmbCustomer, cmbLibrarian, dtpInit, cmbBook };
            
            for(int i=0; i<9; i++) {
                var l = new System.Windows.Forms.Label { Text = lbls[i], Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleRight, AutoSize = true, Margin = new System.Windows.Forms.Padding(0, 0, 5, 0) };
                tlp.Controls.Add(l, 0, i);
                ctrls[i].Dock = System.Windows.Forms.DockStyle.Fill; ctrls[i].Margin = new System.Windows.Forms.Padding(0);
                tlp.Controls.Add(ctrls[i], 1, i);
            }
            this.txtBorrowingID.ReadOnly = true; this.txtBorrowingID.Enabled = false;
            this.txtDuration.ReadOnly = true; this.txtDuration.Enabled = false;
            this.chkReturned.Text = "Returned";
            this.cmbCustomer.DropDownStyle = this.cmbLibrarian.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            var flp = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 60, FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight, Margin = new System.Windows.Forms.Padding(0) };
            System.Windows.Forms.Button[] btns = { btnLoad, btnInsert, btnUpdate, btnDelete, btnClear };
            string[] bts = { "Load", "Insert", "Update", "Delete", "Clear" };
            System.EventHandler[] hndls = { btnLoad_Click, btnInsert_Click, btnUpdate_Click, btnDelete_Click, btnClear_Click };
            for(int i=0; i<5; i++) {
                btns[i].Text = bts[i]; btns[i].Size = new System.Drawing.Size(120, 40); btns[i].Click += hndls[i];
                flp.Controls.Add(btns[i]);
            }

            this.dgvBorrowings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBorrowings.AllowUserToAddRows = false; this.dgvBorrowings.ReadOnly = true;
            this.dgvBorrowings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBorrowings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBorrowings.CellClick += dgvBorrowings_CellClick;

            this.ClientSize = new System.Drawing.Size(1200, 1000);
            this.Controls.Add(dgvBorrowings); this.Controls.Add(flp); this.Controls.Add(tlp); this.Controls.Add(pnlBack);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Borrowing Records";
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.TextBox txtBorrowingID, txtDuration;
        private System.Windows.Forms.DateTimePicker dtpStart, dtpEnd, dtpInit;
        private System.Windows.Forms.CheckBox chkReturned;
        private System.Windows.Forms.ComboBox cmbCustomer, cmbLibrarian, cmbBook;
        private System.Windows.Forms.Button btnLoad, btnInsert, btnUpdate, btnDelete, btnClear, btnBack;
        private System.Windows.Forms.DataGridView dgvBorrowings;
    }
}
