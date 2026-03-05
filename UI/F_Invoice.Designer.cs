namespace UI
{
    partial class F_Invoice
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgv;

        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;

        private Label lblBooking;
        private ComboBox cboBooking;

        private Label lblDiscount;
        private NumericUpDown nudDiscount;

        private Button btnCreate;

        private Label lblInvoiceCode;
        private TextBox txtInvoiceCode;

        private Label lblPaid;
        private Label lblPaidValue;

        private Label lblPaidAt;
        private Label lblPaidAtValue;

        private Label lblPaymentMethod;
        private ComboBox cboPaymentMethod;

        private Button btnPay;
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

            lblBooking = new Label();
            cboBooking = new ComboBox();

            lblDiscount = new Label();
            nudDiscount = new NumericUpDown();

            btnCreate = new Button();

            lblInvoiceCode = new Label();
            txtInvoiceCode = new TextBox();

            lblPaid = new Label();
            lblPaidValue = new Label();

            lblPaidAt = new Label();
            lblPaidAtValue = new Label();

            lblPaymentMethod = new Label();
            cboPaymentMethod = new ComboBox();

            btnPay = new Button();
            btnClear = new Button();

            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiscount).BeginInit();
            SuspendLayout();

            // Search
            lblSearch.Text = "Tìm (Invoice/Booking/Customer):";
            lblSearch.Location = new Point(12, 18);
            lblSearch.AutoSize = true;

            txtSearch.Location = new Point(200, 15);
            txtSearch.Size = new Size(240, 23);

            btnSearch.Text = "Tìm";
            btnSearch.Location = new Point(450, 14);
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

            // Booking
            lblBooking.Text = "Booking Completed:";
            lblBooking.Location = new Point(12, 410);
            lblBooking.AutoSize = true;

            cboBooking.Location = new Point(140, 407);
            cboBooking.Size = new Size(200, 23);
            cboBooking.DropDownStyle = ComboBoxStyle.DropDownList;

            // Discount
            lblDiscount.Text = "Discount:";
            lblDiscount.Location = new Point(360, 410);
            lblDiscount.AutoSize = true;

            nudDiscount.Location = new Point(425, 407);
            nudDiscount.Maximum = 1000000000;
            nudDiscount.DecimalPlaces = 0;
            nudDiscount.ThousandsSeparator = true;
            nudDiscount.Size = new Size(140, 23);

            // Create
            btnCreate.Text = "Tạo hóa đơn";
            btnCreate.Location = new Point(580, 405);
            btnCreate.Size = new Size(110, 28);
            btnCreate.Click += btnCreate_Click;

            // InvoiceCode
            lblInvoiceCode.Text = "InvoiceCode:";
            lblInvoiceCode.Location = new Point(12, 445);
            lblInvoiceCode.AutoSize = true;

            txtInvoiceCode.Location = new Point(140, 442);
            txtInvoiceCode.Size = new Size(200, 23);
            txtInvoiceCode.ReadOnly = true;

            // Paid
            lblPaid.Text = "Trạng thái:";
            lblPaid.Location = new Point(360, 445);
            lblPaid.AutoSize = true;

            lblPaidValue.Text = "-";
            lblPaidValue.Location = new Point(425, 445);
            lblPaidValue.AutoSize = true;
            lblPaidValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // PaidAt
            lblPaidAt.Text = "PaidAt:";
            lblPaidAt.Location = new Point(580, 445);
            lblPaidAt.AutoSize = true;

            lblPaidAtValue.Text = "-";
            lblPaidAtValue.Location = new Point(635, 445);
            lblPaidAtValue.AutoSize = true;

            // PaymentMethod
            lblPaymentMethod.Text = "Payment:";
            lblPaymentMethod.Location = new Point(12, 480);
            lblPaymentMethod.AutoSize = true;

            cboPaymentMethod.Location = new Point(140, 477);
            cboPaymentMethod.Size = new Size(200, 23);
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;

            // Pay
            btnPay.Text = "Thanh toán";
            btnPay.Location = new Point(360, 475);
            btnPay.Size = new Size(110, 28);
            btnPay.Enabled = false; // ✅ mặc định disable, chỉ enable khi chọn invoice chưa paid
            btnPay.Click += btnPay_Click;

            // Clear
            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(480, 475);
            btnClear.Size = new Size(110, 28);
            btnClear.Click += btnClear_Click;

            // Form
            ClientSize = new Size(1184, 531);
            Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch,
                dgv,
                lblBooking, cboBooking,
                lblDiscount, nudDiscount,
                btnCreate,
                lblInvoiceCode, txtInvoiceCode,
                lblPaid, lblPaidValue,
                lblPaidAt, lblPaidAtValue,
                lblPaymentMethod, cboPaymentMethod,
                btnPay, btnClear
            });

            Text = "Quản lý Hóa đơn";
            Load += F_Invoice_Load;

            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiscount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
