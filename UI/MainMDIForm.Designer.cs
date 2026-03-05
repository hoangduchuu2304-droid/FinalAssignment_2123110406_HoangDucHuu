namespace UI
{
    partial class MainMDIForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;

        private ToolStripMenuItem mnuDashboard;
        private ToolStripMenuItem mnuRoomType;
        private ToolStripMenuItem mnuRoom;
        private ToolStripMenuItem mnuCustomer;
        private ToolStripMenuItem mnuService;
        private ToolStripMenuItem mnuBooking;
        private ToolStripMenuItem mnuInvoice;

        private ToolStripMenuItem mnuAccount;
        private ToolStripMenuItem mnuChangePassword;
        private ToolStripMenuItem mnuLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();

            mnuDashboard = new ToolStripMenuItem();
            mnuRoomType = new ToolStripMenuItem();
            mnuRoom = new ToolStripMenuItem();
            mnuCustomer = new ToolStripMenuItem();
            mnuService = new ToolStripMenuItem();
            mnuBooking = new ToolStripMenuItem();
            mnuInvoice = new ToolStripMenuItem();

            mnuAccount = new ToolStripMenuItem();
            mnuChangePassword = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();

            SuspendLayout();

            // menuStrip1
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1000, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // Main menus
            mnuDashboard.Text = "Dashboard";
            mnuDashboard.Click += mnuDashboard_Click;

            mnuRoomType.Text = "Loại phòng";
            mnuRoomType.Click += mnuRoomType_Click;

            mnuRoom.Text = "Phòng";
            mnuRoom.Click += mnuRoom_Click;

            mnuCustomer.Text = "Khách hàng";
            mnuCustomer.Click += mnuCustomer_Click;

            mnuService.Text = "Dịch vụ";
            mnuService.Click += mnuService_Click;

            mnuBooking.Text = "Booking";
            mnuBooking.Click += mnuBooking_Click;

            mnuInvoice.Text = "Hóa đơn";
            mnuInvoice.Click += mnuInvoice_Click;

            // Account menu
            mnuAccount.Text = "Tài khoản";

            mnuChangePassword.Text = "Đổi mật khẩu";
            mnuChangePassword.Click += mnuChangePassword_Click;

            mnuLogout.Text = "Đăng xuất";
            mnuLogout.Click += mnuLogout_Click;

            mnuAccount.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuChangePassword,
                new ToolStripSeparator(),
                mnuLogout
            });

            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                mnuDashboard, mnuRoomType, mnuRoom, mnuCustomer, mnuService, mnuBooking, mnuInvoice,
                mnuAccount
            });

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MainMDIForm";
            Text = "Quản lý khách sạn";
            Load += MainMDIForm_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
