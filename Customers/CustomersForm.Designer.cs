namespace LibraryManagementSystem
{
    partial class CustomersForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            this.txtSSN = new System.Windows.Forms.TextBox(); this.txtFirst = new System.Windows.Forms.TextBox();
            this.txtLast = new System.Windows.Forms.TextBox(); this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button(); this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button(); this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button(); this.btnAddPhone = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvCustomers = new System.Windows.Forms.DataGridView(); this.dgvPhones = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            var pnlBack = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Top, Height = 45, Margin = new System.Windows.Forms.Padding(0) };
            this.btnBack.Text = "Back"; this.btnBack.Size = new System.Drawing.Size(120, 40); this.btnBack.Location = new System.Drawing.Point(0, 0); this.btnBack.Click += btnBack_Click;
            pnlBack.Controls.Add(btnBack);

            var tlpInput = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 200, RowCount = 5, ColumnCount = 3, Margin = new System.Windows.Forms.Padding(0), Padding = new System.Windows.Forms.Padding(0) };
            tlpInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            tlpInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35f));
            tlpInput.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65f));
            for(int i=0; i<5; i++) tlpInput.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));

            string[] lbls = { "SSN:", "First:", "Last:", "Address:", "Phone:" };
            System.Windows.Forms.Control[] ctrls = { txtSSN, txtFirst, txtLast, txtAddress, txtPhone };
            for(int i=0; i<5; i++) {
                var l = new System.Windows.Forms.Label { Text = lbls[i], Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleRight, AutoSize = true, Margin = new System.Windows.Forms.Padding(0, 0, 5, 0) };
                tlpInput.Controls.Add(l, 0, i);
                ctrls[i].Dock = System.Windows.Forms.DockStyle.Fill; ctrls[i].Margin = new System.Windows.Forms.Padding(0);
                tlpInput.Controls.Add(ctrls[i], 1, i);
            }

            var flp = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 60, FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight, Margin = new System.Windows.Forms.Padding(0) };
            System.Windows.Forms.Button[] btns = { btnLoad, btnInsert, btnUpdate, btnDelete, btnClear, btnAddPhone };
            string[] bts = { "Load", "Insert", "Update", "Delete", "Clear", "Add Phone" };
            System.EventHandler[] hndls = { btnLoad_Click, btnInsert_Click, btnUpdate_Click, btnDelete_Click, btnClear_Click, btnAddPhone_Click };
            for(int i=0; i<6; i++) {
                btns[i].Text = bts[i]; btns[i].Size = new System.Drawing.Size(120, 40); btns[i].Click += hndls[i];
                flp.Controls.Add(btns[i]);
            }

            var tlpGrids = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, RowCount = 1, ColumnCount = 2, Margin = new System.Windows.Forms.Padding(0) };
            tlpGrids.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70f));
            tlpGrids.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30f));
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill; this.dgvCustomers.AllowUserToAddRows = false; this.dgvCustomers.ReadOnly = true; this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvCustomers.CellClick += dgvCustomers_CellClick;
            this.dgvPhones.Dock = System.Windows.Forms.DockStyle.Fill; this.dgvPhones.AllowUserToAddRows = false; this.dgvPhones.ReadOnly = true; this.dgvPhones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            tlpGrids.Controls.Add(dgvCustomers, 0, 0); tlpGrids.Controls.Add(dgvPhones, 1, 0);

            this.ClientSize = new System.Drawing.Size(1200, 940);
            this.Controls.Add(tlpGrids); this.Controls.Add(flp); this.Controls.Add(tlpInput); this.Controls.Add(pnlBack);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customers";
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.TextBox txtSSN, txtFirst, txtLast, txtAddress, txtPhone;
        private System.Windows.Forms.Button btnLoad, btnInsert, btnUpdate, btnDelete, btnClear, btnAddPhone, btnBack;
        private System.Windows.Forms.DataGridView dgvCustomers, dgvPhones;
    }
}
