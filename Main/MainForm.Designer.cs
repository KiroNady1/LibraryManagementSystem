namespace LibraryManagementSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
        private void InitializeComponent()
        {
            var tlp = new System.Windows.Forms.TableLayoutPanel { Dock = System.Windows.Forms.DockStyle.Fill, RowCount = 5, ColumnCount = 1 };
            this.btnCustomers = new System.Windows.Forms.Button { Text = "Customers", Dock = System.Windows.Forms.DockStyle.Fill };
            this.btnBooks = new System.Windows.Forms.Button { Text = "Books", Dock = System.Windows.Forms.DockStyle.Fill };
            this.btnLibrarians = new System.Windows.Forms.Button { Text = "Librarians", Dock = System.Windows.Forms.DockStyle.Fill };
            this.btnBorrowing = new System.Windows.Forms.Button { Text = "Borrowing", Dock = System.Windows.Forms.DockStyle.Fill };
            this.btnPublishAgency = new System.Windows.Forms.Button { Text = "Publish Agency", Dock = System.Windows.Forms.DockStyle.Fill };
            
            this.btnCustomers.Click += btnCustomers_Click;
            this.btnBooks.Click += btnBooks_Click;
            this.btnLibrarians.Click += btnLibrarians_Click;
            this.btnBorrowing.Click += btnBorrowing_Click;
            this.btnPublishAgency.Click += btnPublishAgency_Click;

            tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
            tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
            tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
            tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
            tlp.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
            
            tlp.Controls.Add(btnCustomers, 0, 0); tlp.Controls.Add(btnBooks, 0, 1);
            tlp.Controls.Add(btnLibrarians, 0, 2); tlp.Controls.Add(btnBorrowing, 0, 3);
            tlp.Controls.Add(btnPublishAgency, 0, 4);

            this.ClientSize = new System.Drawing.Size(600, 600);
            this.Controls.Add(tlp);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Library Management System";
        }
        private System.Windows.Forms.Button btnCustomers, btnBooks, btnLibrarians, btnBorrowing, btnPublishAgency;
    }
}
