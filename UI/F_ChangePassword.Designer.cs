namespace UI
{
    partial class F_ChangePassword
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;

        private Label lblUsername;
        private Label lblUsernameValue;

        private Label lblOld;
        private TextBox txtOld;

        private Label lblNew;
        private TextBox txtNew;

        private Label lblConfirm;
        private TextBox txtConfirm;

        private CheckBox chkShow;

        private Button btnSave;
        private Button btnClear;
        private Button btnClose;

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
            lblUsernameValue = new Label();

            lblOld = new Label();
            txtOld = new TextBox();

            lblNew = new Label();
            txtNew = new TextBox();

            lblConfirm = new Label();
            txtConfirm = new TextBox();

            chkShow = new CheckBox();

            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();

            SuspendLayout();

            // Title
            lblTitle.Text = "ĐỔI MẬT KHẨU";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(95, 15);

            // Username
            lblUsername.Text = "Tài khoản:";
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(22, 65);

            lblUsernameValue.Text = "-";
            lblUsernameValue.AutoSize = true;
            lblUsernameValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsernameValue.Location = new Point(95, 63);

            // Old password
            lblOld.Text = "Mật khẩu cũ:";
            lblOld.AutoSize = true;
            lblOld.Location = new Point(22, 105);

            txtOld.Location = new Point(125, 102);
            txtOld.Size = new Size(230, 23);

            // New password
            lblNew.Text = "Mật khẩu mới:";
            lblNew.AutoSize = true;
            lblNew.Location = new Point(22, 145);

            txtNew.Location = new Point(125, 142);
            txtNew.Size = new Size(230, 23);

            // Confirm
            lblConfirm.Text = "Xác nhận:";
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(22, 185);

            txtConfirm.Location = new Point(125, 182);
            txtConfirm.Size = new Size(230, 23);

            // Show
            chkShow.Text = "Hiện mật khẩu";
            chkShow.AutoSize = true;
            chkShow.Location = new Point(125, 215);
            chkShow.CheckedChanged += chkShow_CheckedChanged;

            // Buttons
            btnSave.Text = "Lưu";
            btnSave.Location = new Point(125, 255);
            btnSave.Size = new Size(75, 30);
            btnSave.Click += btnSave_Click;

            btnClear.Text = "Làm mới";
            btnClear.Location = new Point(210, 255);
            btnClear.Size = new Size(75, 30);
            btnClear.Click += btnClear_Click;

            btnClose.Text = "Đóng";
            btnClose.Location = new Point(295, 255);
            btnClose.Size = new Size(60, 30);
            btnClose.Click += btnClose_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 310);

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblUsername, lblUsernameValue,
                lblOld, txtOld,
                lblNew, txtNew,
                lblConfirm, txtConfirm,
                chkShow,
                btnSave, btnClear, btnClose
            });

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Text = "Change Password";
            Load += F_ChangePassword_Load;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
