namespace UI
{
    partial class F_RoomType
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgv;
        private TextBox txtName;
        private TextBox txtDesc;
        private NumericUpDown nudPrice;
        private NumericUpDown nudCap;
        private TextBox txtSearch;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;

        private Label lblName;
        private Label lblPrice;
        private Label lblCap;
        private Label lblDesc;
        private Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgv = new DataGridView();
            txtName = new TextBox();
            txtDesc = new TextBox();
            nudPrice = new NumericUpDown();
            nudCap = new NumericUpDown();
            txtSearch = new TextBox();

            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();

            lblName = new Label();
            lblPrice = new Label();
            lblCap = new Label();
            lblDesc = new Label();
            lblSearch = new Label();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCap).BeginInit();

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

            // Inputs
            lblName.Text = "Tên loại:";
            lblName.Location = new Point(12, 410);
            lblName.AutoSize = true;

            txtName.Location = new Point(90, 407);
            txtName.Size = new Size(220, 23);

            lblPrice.Text = "Giá/đêm:";
            lblPrice.Location = new Point(330, 410);
            lblPrice.AutoSize = true;

            nudPrice.Location = new Point(400, 407);
            nudPrice.Maximum = 1000000000;
            nudPrice.DecimalPlaces = 0;
            nudPrice.ThousandsSeparator = true;
            nudPrice.Size = new Size(160, 23);

            lblCap.Text = "Sức chứa:";
            lblCap.Location = new Point(580, 410);
            lblCap.AutoSize = true;

            nudCap.Location = new Point(650, 407);
            nudCap.Minimum = 1;
            nudCap.Maximum = 20;
            nudCap.Value = 2;
            nudCap.Size = new Size(100, 23);

            lblDesc.Text = "Mô tả:";
            lblDesc.Location = new Point(12, 445);
            lblDesc.AutoSize = true;

            txtDesc.Location = new Point(90, 442);
            txtDesc.Size = new Size(660, 60);
            txtDesc.Multiline = true;

            // Buttons
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(780, 405);
            btnAdd.Size = new Size(90, 30);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Sửa";
            btnUpdate.Location = new Point(882, 405);
            btnUpdate.Size = new Size(90, 30);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(780, 442);
            btnDelete.Size = new Size(90, 30);
            btnDelete.Click += btnDelete_Click;

            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(882, 442);
            btnClear.Size = new Size(90, 30);
            btnClear.Click += btnClear_Click;

            // Form
            ClientSize = new Size(984, 531);
            Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch,
                dgv,
                lblName, txtName,
                lblPrice, nudPrice,
                lblCap, nudCap,
                lblDesc, txtDesc,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            Text = "Quản lý Loại phòng";
            Load += F_RoomType_Load;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCap).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
