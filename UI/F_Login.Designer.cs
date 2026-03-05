namespace UI
{
    partial class F_Login
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnExit = new Button();

            SuspendLayout();

            // Title
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(70, 20);

            // Username
            lblUsername.Text = "Tài khoản:";
            lblUsername.Location = new Point(40, 80);
            lblUsername.AutoSize = true;

            txtUsername.Location = new Point(140, 77);
            txtUsername.Size = new Size(180, 23);

            // Password
            lblPassword.Text = "Mật khẩu:";
            lblPassword.Location = new Point(40, 120);
            lblPassword.AutoSize = true;

            txtPassword.Location = new Point(140, 117);
            txtPassword.Size = new Size(180, 23);
            txtPassword.UseSystemPasswordChar = true;

            // Login
            btnLogin.Text = "Đăng nhập";
            btnLogin.Location = new Point(140, 165);
            btnLogin.Size = new Size(90, 30);
            btnLogin.Click += btnLogin_Click;

            // Exit
            btnExit.Text = "Thoát";
            btnExit.Location = new Point(230, 165);
            btnExit.Size = new Size(90, 30);
            btnExit.Click += btnExit_Click;

            // Form
            ClientSize = new Size(380, 230);
            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                btnLogin, btnExit
            });

            Text = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
