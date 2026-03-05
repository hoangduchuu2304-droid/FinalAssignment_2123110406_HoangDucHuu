using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using Application.Services;

namespace UI;

public partial class F_ChangePassword : Form
{
    private readonly AuthService _authService;

    public F_ChangePassword(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private void F_ChangePassword_Load(object sender, EventArgs e)
    {
        if (AppSession.UserId <= 0)
        {
            MessageBox.Show("Bạn chưa đăng nhập. Vui lòng đăng nhập lại.");
            Close();
            return;
        }

        lblUsernameValue.Text = AppSession.Username ?? "-";
        chkShow.Checked = false;
        ApplyPasswordMask();
    }

    private void ApplyPasswordMask()
    {
        var mask = chkShow.Checked ? '\0' : '●';
        txtOld.PasswordChar = mask;
        txtNew.PasswordChar = mask;
        txtConfirm.PasswordChar = mask;
    }

    private void chkShow_CheckedChanged(object sender, EventArgs e)
    {
        ApplyPasswordMask();
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            var oldPass = txtOld.Text;
            var newPass = txtNew.Text;
            var confirm = txtConfirm.Text;

            if (string.IsNullOrWhiteSpace(oldPass) ||
                string.IsNullOrWhiteSpace(newPass) ||
                string.IsNullOrWhiteSpace(confirm))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                return;
            }

            if (!string.Equals(newPass, confirm))
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp.");
                return;
            }

            await _authService.ChangePasswordAsync(AppSession.UserId, oldPass, newPass);

            MessageBox.Show("Đổi mật khẩu thành công! Vui lòng đăng nhập lại.");

            // logout local session
            AppSession.UserId = 0;
            AppSession.Username = "";
            AppSession.Role = "";

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Change Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtOld.Text = "";
        txtNew.Text = "";
        txtConfirm.Text = "";
        txtOld.Focus();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
