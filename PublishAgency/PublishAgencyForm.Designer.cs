namespace LibraryManagementSystem
{
    partial class PublishAgencyForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            this.txtAgencyID = new System.Windows.Forms.TextBox(); this.txtName = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox(); this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button(); this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button(); this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button(); this.btnBack = new System.Windows.Forms.Button();
            this.dgvAgencies = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            // Back button at the absolute top left
            var pnlBack = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Top, Height = 45, Margin = new System.Windows.Forms.Padding(0) };
            this.btnBack.Text = "Back"; this.btnBack.Size = new System.Drawing.Size(120, 40); this.btnBack.Location = new System.Drawing.Point(0, 0); this.btnBack.Click += btnBack_Click;
            pnlBack.Controls.Add(btnBack);

            // Input table
            var tlp = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 200, RowCount = 4, ColumnCount = 3, Margin = new System.Windows.Forms.Padding(0), Padding = new System.Windows.Forms.Padding(0) };
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35f));
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65f));
            for(int i=0; i<4; i++) tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25f));

            string[] lbls = { "Agency ID:", "Name:", "Year:", "Address:" };
            System.Windows.Forms.Control[] ctrls = { txtAgencyID, txtName, txtYear, txtAddress };
            for(int i=0; i<4; i++) {
                var l = new System.Windows.Forms.Label { Text = lbls[i], Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleRight, AutoSize = true, Margin = new System.Windows.Forms.Padding(0, 0, 5, 0) };
                tlp.Controls.Add(l, 0, i);
                ctrls[i].Dock = System.Windows.Forms.DockStyle.Fill; ctrls[i].Margin = new System.Windows.Forms.Padding(0);
                tlp.Controls.Add(ctrls[i], 1, i);
            }

            // Other buttons below inputs
            var flp = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 60, FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight, Margin = new System.Windows.Forms.Padding(0) };
            System.Windows.Forms.Button[] btns = { btnLoad, btnInsert, btnUpdate, btnDelete, btnClear };
            string[] bts = { "Load", "Insert", "Update", "Delete", "Clear" };
            System.EventHandler[] hndls = { btnLoad_Click, btnInsert_Click, btnUpdate_Click, btnDelete_Click, btnClear_Click };
            for(int i=0; i<5; i++) {
                btns[i].Text = bts[i]; btns[i].Size = new System.Drawing.Size(120, 40); btns[i].Click += hndls[i];
                flp.Controls.Add(btns[i]);
            }

            this.dgvAgencies.Dock = System.Windows.Forms.DockStyle.Fill; this.dgvAgencies.AllowUserToAddRows = false; this.dgvAgencies.ReadOnly = true; this.dgvAgencies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvAgencies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvAgencies.CellClick += dgvAgencies_CellClick;

            this.ClientSize = new System.Drawing.Size(1200, 900);
            this.Controls.Add(dgvAgencies);
            this.Controls.Add(flp); 
            this.Controls.Add(tlp);
            this.Controls.Add(pnlBack);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Publish Agencies";
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.TextBox txtAgencyID, txtName, txtYear, txtAddress;
        private System.Windows.Forms.Button btnLoad, btnInsert, btnUpdate, btnDelete, btnClear, btnBack;
        private System.Windows.Forms.DataGridView dgvAgencies;
    }
}
