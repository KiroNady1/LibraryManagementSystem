namespace LibraryManagementSystem
{
    partial class LibrariansForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            this.txtID = new System.Windows.Forms.TextBox(); this.txtName = new System.Windows.Forms.TextBox();
            this.cmbShift = new System.Windows.Forms.ComboBox();
            this.txtTrLibID = new System.Windows.Forms.TextBox(); this.txtTrName = new System.Windows.Forms.TextBox();
            this.numTrAge = new System.Windows.Forms.NumericUpDown();
            this.btnLoadLib = new System.Windows.Forms.Button(); this.btnInsertLib = new System.Windows.Forms.Button();
            this.btnUpdateLib = new System.Windows.Forms.Button(); this.btnDeleteLib = new System.Windows.Forms.Button();
            this.btnLoadTr = new System.Windows.Forms.Button(); this.btnInsertTr = new System.Windows.Forms.Button();
            this.btnDeleteTr = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.dgvLibrarians = new System.Windows.Forms.DataGridView(); this.dgvTrainees = new System.Windows.Forms.DataGridView();
            this.lblLibHeader = new System.Windows.Forms.Label(); this.lblTrHeader = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTrAge)).BeginInit();
            this.SuspendLayout();

            var flpTop = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 50, Margin = new System.Windows.Forms.Padding(0) };
            btnBack.Text = "Back"; btnBack.Size = new System.Drawing.Size(100, 35); btnBack.Click += btnBack_Click;
            flpTop.Controls.Add(btnBack);

            var mainTlp = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, RowCount = 2, ColumnCount = 2, Margin = new System.Windows.Forms.Padding(0) };
            mainTlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220f));
            mainTlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
            mainTlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
            mainTlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));

            var libPnl = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Fill, Margin = new System.Windows.Forms.Padding(5) };
            this.lblLibHeader.Text = "Librarian Section"; this.lblLibHeader.Dock = System.Windows.Forms.DockStyle.Top; this.lblLibHeader.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold); this.lblLibHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; this.lblLibHeader.Height = 30;
            var libTlp = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 100, RowCount = 3, ColumnCount = 2, Margin = new System.Windows.Forms.Padding(0) };
            libTlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            libTlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
            for(int i=0; i<3; i++) libTlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33f));
            this.cmbShift.Items.AddRange(new object[] { "Day", "Night" }); this.cmbShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            AddRow(libTlp, "ID:", txtID, 0); AddRow(libTlp, "Name:", txtName, 1); AddRow(libTlp, "Shift:", cmbShift, 2);
            var libFlp = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 50, Margin = new System.Windows.Forms.Padding(0) };
            AddBtn(libFlp, btnLoadLib, "Load", btnLoadLib_Click); AddBtn(libFlp, btnInsertLib, "Insert", btnInsertLib_Click);
            AddBtn(libFlp, btnUpdateLib, "Update", btnUpdateLib_Click); AddBtn(libFlp, btnDeleteLib, "Delete", btnDeleteLib_Click);
            libPnl.Controls.Add(libFlp); libPnl.Controls.Add(libTlp); libPnl.Controls.Add(lblLibHeader);

            var trPnl = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Fill, Margin = new System.Windows.Forms.Padding(5) };
            this.lblTrHeader.Text = "Trainee Section"; this.lblTrHeader.Dock = System.Windows.Forms.DockStyle.Top; this.lblTrHeader.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold); this.lblTrHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; this.lblTrHeader.Height = 30;
            var trTlp = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 100, RowCount = 3, ColumnCount = 2, Margin = new System.Windows.Forms.Padding(0) };
            trTlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            trTlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
            for(int i=0; i<3; i++) trTlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33f));
            this.numTrAge.Minimum = 18; this.numTrAge.Maximum = 100;
            AddRow(trTlp, "Lib ID:", txtTrLibID, 0); AddRow(trTlp, "Name:", txtTrName, 1); AddRow(trTlp, "Age:", numTrAge, 2);
            var trFlp = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 50, Margin = new System.Windows.Forms.Padding(0) };
            AddBtn(trFlp, btnLoadTr, "Load", btnLoadTr_Click); AddBtn(trFlp, btnInsertTr, "Insert", btnInsertTr_Click);
            AddBtn(trFlp, btnDeleteTr, "Delete", btnDeleteTr_Click); 
            trPnl.Controls.Add(trFlp); trPnl.Controls.Add(trTlp); trPnl.Controls.Add(lblTrHeader);

            this.dgvLibrarians.Dock = System.Windows.Forms.DockStyle.Fill; SetupGrid(dgvLibrarians); dgvLibrarians.CellClick += dgvLibrarians_CellClick;
            this.dgvTrainees.Dock = System.Windows.Forms.DockStyle.Fill; SetupGrid(dgvTrainees);

            mainTlp.Controls.Add(libPnl, 0, 0); mainTlp.Controls.Add(trPnl, 1, 0);
            mainTlp.Controls.Add(dgvLibrarians, 0, 1); mainTlp.Controls.Add(dgvTrainees, 1, 1);

            this.ClientSize = new System.Drawing.Size(1200, 1000);
            this.Controls.Add(mainTlp);
            this.Controls.Add(flpTop);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Librarians & Trainees";
            ((System.ComponentModel.ISupportInitialize)(this.numTrAge)).EndInit();
            this.ResumeLayout(false);
        }
        private void AddRow(System.Windows.Forms.TableLayoutPanel t, string l, System.Windows.Forms.Control c, int r)
        { 
            var lbl = new System.Windows.Forms.Label { Text = l, Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleRight, AutoSize = true, Margin = new System.Windows.Forms.Padding(0,0,5,0) };
            t.Controls.Add(lbl, 0, r); 
            c.Dock = System.Windows.Forms.DockStyle.Fill; c.Margin = new System.Windows.Forms.Padding(0);
            t.Controls.Add(c, 1, r); 
        }
        private void AddBtn(System.Windows.Forms.FlowLayoutPanel f, System.Windows.Forms.Button b, string t, System.EventHandler h)
        { b.Text = t; b.Size = new System.Drawing.Size(100, 35); b.Click += h; f.Controls.Add(b); }
        private void SetupGrid(System.Windows.Forms.DataGridView g)
        { g.AllowUserToAddRows = false; g.ReadOnly = true; g.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; g.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; }
        private System.Windows.Forms.TextBox txtID, txtName, txtTrLibID, txtTrName;
        private System.Windows.Forms.ComboBox cmbShift;
        private System.Windows.Forms.NumericUpDown numTrAge;
        private System.Windows.Forms.Button btnLoadLib, btnInsertLib, btnUpdateLib, btnDeleteLib, btnLoadTr, btnInsertTr, btnDeleteTr, btnBack;
        private System.Windows.Forms.DataGridView dgvLibrarians, dgvTrainees;
        private System.Windows.Forms.Label lblLibHeader, lblTrHeader;
    }
}
