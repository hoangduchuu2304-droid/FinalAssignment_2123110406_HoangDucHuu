namespace UI
{
    partial class F_Service
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgv;

        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;

        private Label lblName;
        private TextBox txtName;

        private Label lblPrice;
        private NumericUpDown nudPrice;

        private Label lblUnit;
        private TextBox txtUnit;

        private Label lblActive;
        private ComboBox cboActive;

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

            lblName = new Label();
            txtName = new TextBox();

            lblPrice = new Label();
            nudPrice = new NumericUpDown();

            lblUnit = new Label();
            txtUnit = new TextBox();

            lblActive = new Label();
            cboActive = new ComboBox();

            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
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

            // Name
            lblName.Text = "Tên dịch vụ:";
            lblName.Location = new Point(12, 410);
            lblName.AutoSize = true;

            txtName.Location = new Point(95, 407);
            txtName.Size = new Size(280, 23);

            // Price
            lblPrice.Text = "Đơn giá:";
            lblPrice.Location = new Point(400, 410);
            lblPrice.AutoSize = true;

            nudPrice.Location = new Point(455, 407);
            nudPrice.Maximum = 1000000000;
            nudPrice.DecimalPlaces = 0;
            nudPrice.ThousandsSeparator = true;
            nudPrice.Size = new Size(160, 23);

            // Unit
            lblUnit.Text = "Đơn vị:";
            lblUnit.Location = new Point(12, 445);
            lblUnit.AutoSize = true;

            txtUnit.Location = new Point(95, 442);
            txtUnit.Size = new Size(280, 23);
            txtUnit.Text = "lần";

            // Active
            lblActive.Text = "Trạng thái:";
            lblActive.Location = new Point(400, 445);
            lblActive.AutoSize = true;

            cboActive.Location = new Point(455, 442);
            cboActive.Size = new Size(160, 23);
            cboActive.DropDownStyle = ComboBoxStyle.DropDownList;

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

            // Form
            ClientSize = new Size(984, 531);
            Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch,
                dgv,
                lblName, txtName,
                lblPrice, nudPrice,
                lblUnit, txtUnit,
                lblActive, cboActive,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            Text = "Quản lý Dịch vụ";
            Load += F_Service_Load;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
