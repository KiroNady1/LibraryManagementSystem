namespace LibraryManagementSystem
{
    partial class BooksForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            this.txtISBN = new System.Windows.Forms.TextBox(); this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtGenre = new System.Windows.Forms.TextBox(); this.txtAuthor = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox(); this.txtCopies = new System.Windows.Forms.TextBox();
            this.cmbAgency = new System.Windows.Forms.ComboBox();
            this.btnLoad = new System.Windows.Forms.Button(); this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button(); this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button(); this.btnBack = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();

            var pnlBack = new System.Windows.Forms.Panel { Dock = System.Windows.Forms.DockStyle.Top, Height = 45, Margin = new System.Windows.Forms.Padding(0) };
            this.btnBack.Text = "Back"; this.btnBack.Size = new System.Drawing.Size(120, 40); this.btnBack.Location = new System.Drawing.Point(0, 0); this.btnBack.Click += btnBack_Click;
            pnlBack.Controls.Add(btnBack);

            var tlp = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 250, RowCount = 7, ColumnCount = 3, Margin = new System.Windows.Forms.Padding(0), Padding = new System.Windows.Forms.Padding(0) };
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35f));
            tlp.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65f));
            for(int i=0; i<7; i++) tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28f));
            
            string[] lbls = { "ISBN:", "Title:", "Genre:", "Author:", "Price:", "Copies:", "Agency:" };
            System.Windows.Forms.Control[] ctrls = { txtISBN, txtTitle, txtGenre, txtAuthor, txtPrice, txtCopies, cmbAgency };
            for(int i=0; i<7; i++) {
                var l = new System.Windows.Forms.Label { Text = lbls[i], Dock = System.Windows.Forms.DockStyle.Fill, TextAlign = System.Drawing.ContentAlignment.MiddleRight, AutoSize = true, Margin = new System.Windows.Forms.Padding(0, 0, 5, 0) };
                tlp.Controls.Add(l, 0, i);
                ctrls[i].Dock = System.Windows.Forms.DockStyle.Fill; ctrls[i].Margin = new System.Windows.Forms.Padding(0);
                tlp.Controls.Add(ctrls[i], 1, i);
            }
            this.cmbAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            var flp = new System.Windows.Forms.FlowLayoutPanel { Dock = System.Windows.Forms.DockStyle.Top, Height = 60, FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight, Margin = new System.Windows.Forms.Padding(0) };
            System.Windows.Forms.Button[] btns = { btnLoad, btnInsert, btnUpdate, btnDelete, btnClear };
            string[] bts = { "Load", "Insert", "Update", "Delete", "Clear" };
            System.EventHandler[] hndls = { btnLoad_Click, btnInsert_Click, btnUpdate_Click, btnDelete_Click, btnClear_Click };
            for(int i=0; i<5; i++) {
                btns[i].Text = bts[i]; btns[i].Size = new System.Drawing.Size(120, 40); btns[i].Click += hndls[i];
                flp.Controls.Add(btns[i]);
            }

            this.dgvBooks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBooks.AllowUserToAddRows = false; this.dgvBooks.ReadOnly = true;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.CellClick += dgvBooks_CellClick;

            this.ClientSize = new System.Drawing.Size(1200, 1000);
            this.Controls.Add(dgvBooks); this.Controls.Add(flp); this.Controls.Add(tlp); this.Controls.Add(pnlBack);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Books";
            this.ResumeLayout(false);
        }
        private System.Windows.Forms.TextBox txtISBN, txtTitle, txtGenre, txtAuthor, txtPrice, txtCopies;
        private System.Windows.Forms.ComboBox cmbAgency;
        private System.Windows.Forms.Button btnLoad, btnInsert, btnUpdate, btnDelete, btnClear, btnBack;
        private System.Windows.Forms.DataGridView dgvBooks;
    }
}
