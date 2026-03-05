using System;
using System.Windows.Forms;
using System.Drawing;

namespace UI
{
    partial class F_Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;

        private Label lblFrom;
        private DateTimePicker dtFrom;

        private Label lblTo;
        private DateTimePicker dtTo;

        private Button btnRefresh;

        // ====== New: header/filter panel + card panels (UI only) ======
        private Panel pnlHeader;
        private Panel cardRooms;
        private Panel cardBookings;
        private Panel cardInvoices;
        private Panel cardRevenue;

        private Label lblRoomsHeader;
        private Label lblBookingsHeader;
        private Label lblInvoicesHeader;
        private Label lblRevenueHeader;

        // ====== Keep original fields (for logic binding) ======
        private GroupBox grpRooms;
        private Label lblTotalRooms;
        private Label lblTotalRoomsValue;
        private Label lblAvailableRooms;
        private Label lblAvailableRoomsValue;
        private Label lblOccupiedRooms;
        private Label lblOccupiedRoomsValue;

        private GroupBox grpBookings;
        private Label lblTotalBookings;
        private Label lblTotalBookingsValue;
        private Label lblActiveBookings;
        private Label lblActiveBookingsValue;
        private Label lblCompletedBookings;
        private Label lblCompletedBookingsValue;
        private Label lblCancelledBookings;
        private Label lblCancelledBookingsValue;

        private GroupBox grpInvoices;
        private Label lblTotalInvoices;
        private Label lblTotalInvoicesValue;
        private Label lblUnpaidInvoices;
        private Label lblUnpaidInvoicesValue;
        private Label lblPaidInvoices;
        private Label lblPaidInvoicesValue;

        private GroupBox grpRevenue;
        private Label lblRevenue;
        private Label lblRevenueValue;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ===== Fonts/colors =====
            var fontTitle = new Font("Segoe UI", 16F, FontStyle.Bold);
            var fontHeader = new Font("Segoe UI", 11F, FontStyle.Bold);
            var fontLabel = new Font("Segoe UI", 10F, FontStyle.Regular);
            var fontValue = new Font("Segoe UI", 14F, FontStyle.Bold);
            var fontValueSmall = new Font("Segoe UI", 11F, FontStyle.Bold);

            var cBg = Color.FromArgb(245, 247, 250);
            var cCard = Color.White;
            var cPrimary = Color.FromArgb(33, 150, 243);     // blue
            var cSuccess = Color.FromArgb(46, 125, 50);      // green
            var cWarning = Color.FromArgb(245, 124, 0);      // orange
            var cDanger = Color.FromArgb(211, 47, 47);       // red
            var cText = Color.FromArgb(33, 33, 33);
            var cSub = Color.FromArgb(97, 97, 97);
            var cBorder = Color.FromArgb(224, 224, 224);

            // ===== Controls =====
            lblTitle = new Label();

            lblFrom = new Label();
            dtFrom = new DateTimePicker();

            lblTo = new Label();
            dtTo = new DateTimePicker();

            btnRefresh = new Button();

            pnlHeader = new Panel();

            // Cards
            cardRooms = new Panel();
            cardBookings = new Panel();
            cardInvoices = new Panel();
            cardRevenue = new Panel();

            lblRoomsHeader = new Label();
            lblBookingsHeader = new Label();
            lblInvoicesHeader = new Label();
            lblRevenueHeader = new Label();

            // Keep original groups (but we will not use their borders; we place content into cards)
            grpRooms = new GroupBox();
            lblTotalRooms = new Label();
            lblTotalRoomsValue = new Label();
            lblAvailableRooms = new Label();
            lblAvailableRoomsValue = new Label();
            lblOccupiedRooms = new Label();
            lblOccupiedRoomsValue = new Label();

            grpBookings = new GroupBox();
            lblTotalBookings = new Label();
            lblTotalBookingsValue = new Label();
            lblActiveBookings = new Label();
            lblActiveBookingsValue = new Label();
            lblCompletedBookings = new Label();
            lblCompletedBookingsValue = new Label();
            lblCancelledBookings = new Label();
            lblCancelledBookingsValue = new Label();

            grpInvoices = new GroupBox();
            lblTotalInvoices = new Label();
            lblTotalInvoicesValue = new Label();
            lblUnpaidInvoices = new Label();
            lblUnpaidInvoicesValue = new Label();
            lblPaidInvoices = new Label();
            lblPaidInvoicesValue = new Label();

            grpRevenue = new GroupBox();
            lblRevenue = new Label();
            lblRevenueValue = new Label();

            SuspendLayout();

            // ===== Form =====
            BackColor = cBg;
            ClientSize = new Size(860, 520);
            Text = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;

            // ===== Title =====
            lblTitle.Text = "Dashboard - Hotel Manager";
            lblTitle.Font = fontTitle;
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = cText;
            lblTitle.Location = new Point(18, 16);

            // ===== Header/Filter panel =====
            pnlHeader.Location = new Point(18, 60);
            pnlHeader.Size = new Size(824, 56);
            pnlHeader.BackColor = cCard;
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;

            // From
            lblFrom.Text = "Từ ngày";
            lblFrom.AutoSize = true;
            lblFrom.Font = fontLabel;
            lblFrom.ForeColor = cSub;
            lblFrom.Location = new Point(14, 18);

            dtFrom.Format = DateTimePickerFormat.Short;
            dtFrom.Location = new Point(72, 15);
            dtFrom.Size = new Size(130, 23);

            // To
            lblTo.Text = "Đến ngày";
            lblTo.AutoSize = true;
            lblTo.Font = fontLabel;
            lblTo.ForeColor = cSub;
            lblTo.Location = new Point(220, 18);

            dtTo.Format = DateTimePickerFormat.Short;
            dtTo.Location = new Point(288, 15);
            dtTo.Size = new Size(130, 23);

            // Refresh button
            btnRefresh.Text = "Làm mới";
            btnRefresh.Location = new Point(440, 13);
            btnRefresh.Size = new Size(110, 30);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.BackColor = cPrimary;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click;

            // simple hover (UI only)
            btnRefresh.MouseEnter += (s, e) => btnRefresh.BackColor = Color.FromArgb(25, 118, 210);
            btnRefresh.MouseLeave += (s, e) => btnRefresh.BackColor = cPrimary;

            pnlHeader.Controls.AddRange(new Control[]
            {
                lblFrom, dtFrom,
                lblTo, dtTo,
                btnRefresh
            });

            // ===== Card helper (inline style) =====
            void StyleCard(Panel p)
            {
                p.BackColor = cCard;
                p.BorderStyle = BorderStyle.FixedSingle;
            }

            StyleCard(cardRooms);
            StyleCard(cardBookings);
            StyleCard(cardInvoices);
            StyleCard(cardRevenue);

            // Layout cards (2x2)
            cardRooms.Location = new Point(18, 130);
            cardRooms.Size = new Size(404, 170);

            cardBookings.Location = new Point(438, 130);
            cardBookings.Size = new Size(404, 170);

            cardInvoices.Location = new Point(18, 315);
            cardInvoices.Size = new Size(404, 170);

            cardRevenue.Location = new Point(438, 315);
            cardRevenue.Size = new Size(404, 170);

            // ===== Card headers =====
            lblRoomsHeader.Text = "Phòng";
            lblRoomsHeader.Font = fontHeader;
            lblRoomsHeader.AutoSize = true;
            lblRoomsHeader.ForeColor = cText;
            lblRoomsHeader.Location = new Point(14, 12);

            lblBookingsHeader.Text = "Booking";
            lblBookingsHeader.Font = fontHeader;
            lblBookingsHeader.AutoSize = true;
            lblBookingsHeader.ForeColor = cText;
            lblBookingsHeader.Location = new Point(14, 12);

            lblInvoicesHeader.Text = "Hóa đơn";
            lblInvoicesHeader.Font = fontHeader;
            lblInvoicesHeader.AutoSize = true;
            lblInvoicesHeader.ForeColor = cText;
            lblInvoicesHeader.Location = new Point(14, 12);

            lblRevenueHeader.Text = "Doanh thu (Paid)";
            lblRevenueHeader.Font = fontHeader;
            lblRevenueHeader.AutoSize = true;
            lblRevenueHeader.ForeColor = cText;
            lblRevenueHeader.Location = new Point(14, 12);

            // ===== Rooms content =====
            lblTotalRooms.Text = "Tổng phòng";
            lblTotalRooms.Font = fontLabel;
            lblTotalRooms.ForeColor = cSub;
            lblTotalRooms.AutoSize = true;
            lblTotalRooms.Location = new Point(16, 52);

            lblTotalRoomsValue.Text = "0";
            lblTotalRoomsValue.Font = fontValue;
            lblTotalRoomsValue.ForeColor = cPrimary;
            lblTotalRoomsValue.AutoSize = true;
            lblTotalRoomsValue.Location = new Point(260, 46);

            lblAvailableRooms.Text = "Phòng trống";
            lblAvailableRooms.Font = fontLabel;
            lblAvailableRooms.ForeColor = cSub;
            lblAvailableRooms.AutoSize = true;
            lblAvailableRooms.Location = new Point(16, 92);

            lblAvailableRoomsValue.Text = "0";
            lblAvailableRoomsValue.Font = fontValueSmall;
            lblAvailableRoomsValue.ForeColor = cSuccess;
            lblAvailableRoomsValue.AutoSize = true;
            lblAvailableRoomsValue.Location = new Point(260, 90);

            lblOccupiedRooms.Text = "Phòng đang ở";
            lblOccupiedRooms.Font = fontLabel;
            lblOccupiedRooms.ForeColor = cSub;
            lblOccupiedRooms.AutoSize = true;
            lblOccupiedRooms.Location = new Point(16, 126);

            lblOccupiedRoomsValue.Text = "0";
            lblOccupiedRoomsValue.Font = fontValueSmall;
            lblOccupiedRoomsValue.ForeColor = cWarning;
            lblOccupiedRoomsValue.AutoSize = true;
            lblOccupiedRoomsValue.Location = new Point(260, 124);

            // ===== Bookings content =====
            lblTotalBookings.Text = "Tổng booking";
            lblTotalBookings.Font = fontLabel;
            lblTotalBookings.ForeColor = cSub;
            lblTotalBookings.AutoSize = true;
            lblTotalBookings.Location = new Point(16, 52);

            lblTotalBookingsValue.Text = "0";
            lblTotalBookingsValue.Font = fontValue;
            lblTotalBookingsValue.ForeColor = cPrimary;
            lblTotalBookingsValue.AutoSize = true;
            lblTotalBookingsValue.Location = new Point(290, 46);

            lblActiveBookings.Text = "Đang hoạt động";
            lblActiveBookings.Font = fontLabel;
            lblActiveBookings.ForeColor = cSub;
            lblActiveBookings.AutoSize = true;
            lblActiveBookings.Location = new Point(16, 92);

            lblActiveBookingsValue.Text = "0";
            lblActiveBookingsValue.Font = fontValueSmall;
            lblActiveBookingsValue.ForeColor = cSuccess;
            lblActiveBookingsValue.AutoSize = true;
            lblActiveBookingsValue.Location = new Point(290, 90);

            lblCompletedBookings.Text = "Hoàn tất";
            lblCompletedBookings.Font = fontLabel;
            lblCompletedBookings.ForeColor = cSub;
            lblCompletedBookings.AutoSize = true;
            lblCompletedBookings.Location = new Point(16, 126);

            lblCompletedBookingsValue.Text = "0";
            lblCompletedBookingsValue.Font = fontValueSmall;
            lblCompletedBookingsValue.ForeColor = cSuccess;
            lblCompletedBookingsValue.AutoSize = true;
            lblCompletedBookingsValue.Location = new Point(290, 124);

            lblCancelledBookings.Text = "Đã hủy";
            lblCancelledBookings.Font = fontLabel;
            lblCancelledBookings.ForeColor = cSub;
            lblCancelledBookings.AutoSize = true;
            lblCancelledBookings.Location = new Point(210, 126);

            lblCancelledBookingsValue.Text = "0";
            lblCancelledBookingsValue.Font = fontValueSmall;
            lblCancelledBookingsValue.ForeColor = cDanger;
            lblCancelledBookingsValue.AutoSize = true;
            lblCancelledBookingsValue.Location = new Point(290, 124);

            // ===== Invoices content =====
            lblTotalInvoices.Text = "Tổng hóa đơn";
            lblTotalInvoices.Font = fontLabel;
            lblTotalInvoices.ForeColor = cSub;
            lblTotalInvoices.AutoSize = true;
            lblTotalInvoices.Location = new Point(16, 52);

            lblTotalInvoicesValue.Text = "0";
            lblTotalInvoicesValue.Font = fontValue;
            lblTotalInvoicesValue.ForeColor = cPrimary;
            lblTotalInvoicesValue.AutoSize = true;
            lblTotalInvoicesValue.Location = new Point(260, 46);

            lblUnpaidInvoices.Text = "Chưa thanh toán";
            lblUnpaidInvoices.Font = fontLabel;
            lblUnpaidInvoices.ForeColor = cSub;
            lblUnpaidInvoices.AutoSize = true;
            lblUnpaidInvoices.Location = new Point(16, 92);

            lblUnpaidInvoicesValue.Text = "0";
            lblUnpaidInvoicesValue.Font = fontValueSmall;
            lblUnpaidInvoicesValue.ForeColor = cDanger;
            lblUnpaidInvoicesValue.AutoSize = true;
            lblUnpaidInvoicesValue.Location = new Point(260, 90);

            lblPaidInvoices.Text = "Đã thanh toán";
            lblPaidInvoices.Font = fontLabel;
            lblPaidInvoices.ForeColor = cSub;
            lblPaidInvoices.AutoSize = true;
            lblPaidInvoices.Location = new Point(16, 126);

            lblPaidInvoicesValue.Text = "0";
            lblPaidInvoicesValue.Font = fontValueSmall;
            lblPaidInvoicesValue.ForeColor = cSuccess;
            lblPaidInvoicesValue.AutoSize = true;
            lblPaidInvoicesValue.Location = new Point(260, 124);

            // ===== Revenue content =====
            lblRevenue.Text = "Tổng doanh thu";
            lblRevenue.Font = fontLabel;
            lblRevenue.ForeColor = cSub;
            lblRevenue.AutoSize = true;
            lblRevenue.Location = new Point(16, 70);

            lblRevenueValue.Text = "0 VND";
            lblRevenueValue.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRevenueValue.ForeColor = cSuccess;
            lblRevenueValue.AutoSize = true;
            lblRevenueValue.Location = new Point(170, 60);

            // ===== Add controls into cards =====
            cardRooms.Controls.AddRange(new Control[]
            {
                lblRoomsHeader,
                lblTotalRooms, lblTotalRoomsValue,
                lblAvailableRooms, lblAvailableRoomsValue,
                lblOccupiedRooms, lblOccupiedRoomsValue
            });

            cardBookings.Controls.AddRange(new Control[]
            {
                lblBookingsHeader,
                lblTotalBookings, lblTotalBookingsValue,
                lblActiveBookings, lblActiveBookingsValue,
                lblCompletedBookings, lblCompletedBookingsValue,
                lblCancelledBookings, lblCancelledBookingsValue
            });

            cardInvoices.Controls.AddRange(new Control[]
            {
                lblInvoicesHeader,
                lblTotalInvoices, lblTotalInvoicesValue,
                lblUnpaidInvoices, lblUnpaidInvoicesValue,
                lblPaidInvoices, lblPaidInvoicesValue
            });

            cardRevenue.Controls.AddRange(new Control[]
            {
                lblRevenueHeader,
                lblRevenue, lblRevenueValue
            });

            // ===== Hide groupboxes (keep fields but not shown) =====
            // Vì bạn đã khai báo GroupBox fields trong file này,
            // ta không xóa để tránh ảnh hưởng code khác, chỉ không add lên Controls.
            grpRooms.Visible = false;
            grpBookings.Visible = false;
            grpInvoices.Visible = false;
            grpRevenue.Visible = false;

            // ===== Add to form =====
            Controls.AddRange(new Control[]
            {
                lblTitle,
                pnlHeader,
                cardRooms,
                cardBookings,
                cardInvoices,
                cardRevenue
            });

            Load += F_Dashboard_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
