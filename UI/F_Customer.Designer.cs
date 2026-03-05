namespace UI
{
    partial class F_Customer
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgv;

        private Button btnExportExcel;


        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;

        private Label lblFullName;
        private TextBox txtFullName;

        private Label lblCCCD;
        private TextBox txtCCCD;

        private Label lblPhone;
        private TextBox txtPhone;

        private Label lblEmail;
        private TextBox txtEmail;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgv = new DataGridView();

            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();

            lblFullName = new Label();
            txtFullName = new TextBox();

            lblCCCD = new Label();
            txtCCCD = new TextBox();

            lblPhone = new Label();
            txtPhone = new TextBox();

            lblEmail = new Label();
            txtEmail = new TextBox();

            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            // Search
            lblSearch.Text = "Tìm:";
            lblSearch.Location = new Point(12, 18);
            lblSearch.AutoSize = true;

            txtSearch.Location = new Point(50, 15);
            txtSearch.Size = new Size(250, 23);

            btnSearch.Text = "Tìm";
            btnSearch.Location = new Point(310, 14);
            btnSearch.Size = new Size(80, 25);
            btnSearch.Click += btnSearch_Click;

            // dgv
            dgv.Location = new Point(12, 55);
            dgv.Size = new Size(960, 330);
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.CellClick += dgv_CellClick;

            // FullName
            lblFullName.Text = "Họ tên:";
            lblFullName.Location = new Point(12, 410);
            lblFullName.AutoSize = true;

            txtFullName.Location = new Point(80, 407);
            txtFullName.Size = new Size(300, 23);

            // CCCD
            lblCCCD.Text = "CCCD:";
            lblCCCD.Location = new Point(400, 410);
            lblCCCD.AutoSize = true;

            txtCCCD.Location = new Point(455, 407);
            txtCCCD.Size = new Size(200, 23);

            // Phone
            lblPhone.Text = "SĐT:";
            lblPhone.Location = new Point(12, 445);
            lblPhone.AutoSize = true;

            txtPhone.Location = new Point(80, 442);
            txtPhone.Size = new Size(300, 23);

            // Email
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(400, 445);
            lblEmail.AutoSize = true;

            txtEmail.Location = new Point(455, 442);
            txtEmail.Size = new Size(200, 23);

            // Buttons
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(700, 405);
            btnAdd.Size = new Size(80, 30);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Sửa";
            btnUpdate.Location = new Point(790, 405);
            btnUpdate.Size = new Size(80, 30);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(880, 405);
            btnDelete.Size = new Size(80, 30);
            btnDelete.Click += btnDelete_Click;

            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(700, 442);
            btnClear.Size = new Size(260, 30);
            btnClear.Click += btnClear_Click;

            btnExportExcel = new Button();

            // ✅ Export Excel (đặt cạnh nút Làm mới)
            btnExportExcel.Text = "Xuất Excel";
            btnExportExcel.Location = new Point(900, 475);
            btnExportExcel.Size = new Size(80, 30);
            btnExportExcel.Click += btnExportExcel_Click;

            // nhớ add vào Controls
            Controls.Add(btnExportExcel);


            // Form
            ClientSize = new Size(984, 531);
            Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch,
                dgv,
                lblFullName, txtFullName,
                lblCCCD, txtCCCD,
                lblPhone, txtPhone,
                lblEmail, txtEmail,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            Text = "Quản lý Khách hàng";
            Load += F_Customer_Load;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
