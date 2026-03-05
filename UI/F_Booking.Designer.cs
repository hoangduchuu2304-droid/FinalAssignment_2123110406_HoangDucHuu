namespace UI
{
    partial class F_Booking
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgv;

        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;

        private Label lblBookingCode;
        private TextBox txtBookingCode;

        private Label lblCustomer;
        private ComboBox cboCustomer;

        private Label lblRoom;
        private ComboBox cboRoom;

        private Label lblCheckIn;
        private DateTimePicker dtCheckIn;

        private Label lblCheckOut;
        private DateTimePicker dtCheckOut;

        private Label lblStatus;
        private Label lblStatusValue;

        private Button btnAdd;
        private Button btnCheckIn;
        private Button btnComplete;
        private Button btnCancel;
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

            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();

            lblBookingCode = new Label();
            txtBookingCode = new TextBox();

            lblCustomer = new Label();
            cboCustomer = new ComboBox();

            lblRoom = new Label();
            cboRoom = new ComboBox();

            lblCheckIn = new Label();
            dtCheckIn = new DateTimePicker();

            lblCheckOut = new Label();
            dtCheckOut = new DateTimePicker();

            lblStatus = new Label();
            lblStatusValue = new Label();

            btnAdd = new Button();
            btnCheckIn = new Button();
            btnComplete = new Button();
            btnCancel = new Button();
            btnClear = new Button();

            // ✅ NEW
            btnExportExcel = new Button();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();

            // Search
            lblSearch.Text = "Tìm (BookingCode):";
            lblSearch.Location = new Point(12, 18);
            lblSearch.AutoSize = true;

            txtSearch.Location = new Point(135, 15);
            txtSearch.Size = new Size(220, 23);

            btnSearch.Text = "Tìm";
            btnSearch.Location = new Point(365, 14);
            btnSearch.Size = new Size(80, 25);
            btnSearch.Click += btnSearch_Click;

            // dgv
            dgv.Location = new Point(12, 55);
            dgv.Size = new Size(1160, 330);
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.CellClick += dgv_CellClick;

            // BookingCode
            lblBookingCode.Text = "BookingCode:";
            lblBookingCode.Location = new Point(12, 410);
            lblBookingCode.AutoSize = true;

            txtBookingCode.Location = new Point(95, 407);
            txtBookingCode.Size = new Size(260, 23);
            txtBookingCode.ReadOnly = true;

            // Customer
            lblCustomer.Text = "Khách hàng:";
            lblCustomer.Location = new Point(380, 410);
            lblCustomer.AutoSize = true;

            cboCustomer.Location = new Point(460, 407);
            cboCustomer.Size = new Size(250, 23);
            cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;

            // Room
            lblRoom.Text = "Phòng:";
            lblRoom.Location = new Point(740, 410);
            lblRoom.AutoSize = true;

            cboRoom.Location = new Point(790, 407);
            cboRoom.Size = new Size(180, 23);
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;

            // CheckIn
            lblCheckIn.Text = "CheckIn:";
            lblCheckIn.Location = new Point(12, 445);
            lblCheckIn.AutoSize = true;

            dtCheckIn.Location = new Point(95, 442);
            dtCheckIn.Size = new Size(260, 23);
            dtCheckIn.Format = DateTimePickerFormat.Short;

            // CheckOut
            lblCheckOut.Text = "CheckOut:";
            lblCheckOut.Location = new Point(380, 445);
            lblCheckOut.AutoSize = true;

            dtCheckOut.Location = new Point(460, 442);
            dtCheckOut.Size = new Size(250, 23);
            dtCheckOut.Format = DateTimePickerFormat.Short;

            // Status
            lblStatus.Text = "Status:";
            lblStatus.Location = new Point(740, 445);
            lblStatus.AutoSize = true;

            lblStatusValue.Text = "-";
            lblStatusValue.Location = new Point(790, 445);
            lblStatusValue.AutoSize = true;
            lblStatusValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Buttons (hàng dưới)
            btnAdd.Text = "Tạo Booking";
            btnAdd.Location = new Point(12, 485);
            btnAdd.Size = new Size(140, 32);
            btnAdd.Click += btnAdd_Click;

            btnCheckIn.Text = "Check In";
            btnCheckIn.Location = new Point(160, 485);
            btnCheckIn.Size = new Size(110, 32);
            btnCheckIn.Enabled = false; // enable theo Status = Reserved
            btnCheckIn.Click += btnCheckIn_Click;

            btnComplete.Text = "Hoàn tất";
            btnComplete.Location = new Point(280, 485);
            btnComplete.Size = new Size(110, 32);
            btnComplete.Enabled = false; // enable theo Status = CheckedIn
            btnComplete.Click += btnComplete_Click;

            btnCancel.Text = "Hủy";
            btnCancel.Location = new Point(400, 485);
            btnCancel.Size = new Size(110, 32);
            btnCancel.Enabled = false; // enable theo Status
            btnCancel.Click += btnCancel_Click;

            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(520, 485);
            btnClear.Size = new Size(110, 32);
            btnClear.Click += btnClear_Click;

            // ✅ NEW: Export Excel
            btnExportExcel.Text = "Xuất Excel";
            btnExportExcel.Location = new Point(640, 485);
            btnExportExcel.Size = new Size(110, 32);
            btnExportExcel.Click += btnExportExcel_Click;

            // Form
            ClientSize = new Size(1184, 541);
            Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch,
                dgv,
                lblBookingCode, txtBookingCode,
                lblCustomer, cboCustomer,
                lblRoom, cboRoom,
                lblCheckIn, dtCheckIn,
                lblCheckOut, dtCheckOut,
                lblStatus, lblStatusValue,
                btnAdd, btnCheckIn, btnComplete, btnCancel, btnClear, btnExportExcel
            });

            Text = "Quản lý Booking";
            Load += F_Booking_Load;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
