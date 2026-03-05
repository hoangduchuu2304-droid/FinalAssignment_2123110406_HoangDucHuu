namespace UI
{
    partial class F_Room
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgv;

        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblSearch;

        private Label lblRoomNumber;
        private TextBox txtRoomNumber;

        private Label lblRoomType;
        private ComboBox cboRoomType;

        private Label lblStatus;
        private ComboBox cboStatus;

        private Label lblNote;
        private TextBox txtNote;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // ✅ NEW: Export Excel
        private Button btnExportExcel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgv = new DataGridView();

            txtSearch = new TextBox();
            btnSearch = new Button();
            lblSearch = new Label();

            lblRoomNumber = new Label();
            txtRoomNumber = new TextBox();

            lblRoomType = new Label();
            cboRoomType = new ComboBox();

            lblStatus = new Label();
            cboStatus = new ComboBox();

            lblNote = new Label();
            txtNote = new TextBox();

            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            // ✅ NEW
            btnExportExcel = new Button();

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

            // RoomNumber
            lblRoomNumber.Text = "Số/Tên phòng:";
            lblRoomNumber.Location = new Point(12, 410);
            lblRoomNumber.AutoSize = true;

            txtRoomNumber.Location = new Point(110, 407);
            txtRoomNumber.Size = new Size(200, 23);

            // RoomType
            lblRoomType.Text = "Loại phòng:";
            lblRoomType.Location = new Point(330, 410);
            lblRoomType.AutoSize = true;

            cboRoomType.Location = new Point(410, 407);
            cboRoomType.Size = new Size(220, 23);
            cboRoomType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Status
            lblStatus.Text = "Trạng thái:";
            lblStatus.Location = new Point(650, 410);
            lblStatus.AutoSize = true;

            cboStatus.Location = new Point(720, 407);
            cboStatus.Size = new Size(150, 23);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            // Note
            lblNote.Text = "Ghi chú:";
            lblNote.Location = new Point(12, 445);
            lblNote.AutoSize = true;

            txtNote.Location = new Point(110, 442);
            txtNote.Size = new Size(520, 60);
            txtNote.Multiline = true;

            // Buttons
            btnAdd.Text = "Thêm";
            btnAdd.Location = new Point(720, 440);
            btnAdd.Size = new Size(80, 30);
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Text = "Sửa";
            btnUpdate.Location = new Point(810, 440);
            btnUpdate.Size = new Size(80, 30);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(900, 440);
            btnDelete.Size = new Size(80, 30);
            btnDelete.Click += btnDelete_Click;

            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(720, 475);
            btnClear.Size = new Size(170, 30);
            btnClear.Click += btnClear_Click;

            // ✅ Export Excel (đặt cạnh nút Làm mới)
            btnExportExcel.Text = "Xuất Excel";
            btnExportExcel.Location = new Point(900, 475);
            btnExportExcel.Size = new Size(80, 30);
            btnExportExcel.Click += btnExportExcel_Click;

            // Form
            ClientSize = new Size(984, 531);
            Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch,
                dgv,
                lblRoomNumber, txtRoomNumber,
                lblRoomType, cboRoomType,
                lblStatus, cboStatus,
                lblNote, txtNote,
                btnAdd, btnUpdate, btnDelete, btnClear, btnExportExcel
            });

            Text = "Quản lý Phòng";
            Load += F_Room_Load;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
