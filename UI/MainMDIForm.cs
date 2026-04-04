using System;
using System.Linq;
using System.Windows.Forms;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace UI;

public partial class MainMDIForm : Form
{
    private readonly IServiceProvider _sp;

    // Menu cha (tạo runtime) - chỉ để layout UI
    private ToolStripMenuItem? _mnuOverview;
    private ToolStripMenuItem? _mnuCatalog;
    private ToolStripMenuItem? _mnuOperations;
    private ToolStripMenuItem? _mnuSystem;

    public MainMDIForm(IServiceProvider sp)
    {
        InitializeComponent();
        _sp = sp;
    }

    private void MainMDIForm_Load(object sender, EventArgs e)
    {
        // Chỉ thay đổi bố cục hiển thị menu (không thay logic)
        RebuildMenuLayout();

        // Logic phân quyền giữ nguyên
        ApplyPermissions();

        // Nếu muốn mở Dashboard mặc định:
        // OpenChild<F_Dashboard>();
    }

    /// <summary>
    /// Thiết kế lại UI menu strip: gom nhóm theo module.
    /// DÙNG LẠI các ToolStripMenuItem hiện có (mnuDashboard, mnuRoomType, ...)
    /// để không ảnh hưởng logic ApplyPermissions và các click handler.
    /// </summary>
    private void RebuildMenuLayout()
    {
        // Tạo các menu cha (runtime)
        _mnuOverview = new ToolStripMenuItem("Tổng quan");
        _mnuCatalog = new ToolStripMenuItem("Danh mục");
        _mnuOperations = new ToolStripMenuItem("Nghiệp vụ");
        _mnuSystem = new ToolStripMenuItem("Hệ thống");

        // Clear toàn bộ item trên strip và build lại
        // (DÙNG LẠI item cũ -> không mất event handler)
        menuStrip1.Items.Clear();

        // Tổng quan
        _mnuOverview.DropDownItems.Add(mnuDashboard);

        // Danh mục
        _mnuCatalog.DropDownItems.Add(mnuRoomType);
        _mnuCatalog.DropDownItems.Add(mnuRoom);
        _mnuCatalog.DropDownItems.Add(mnuService);

        // Nghiệp vụ
        _mnuOperations.DropDownItems.Add(mnuCustomer);
        _mnuOperations.DropDownItems.Add(mnuBooking);
        _mnuOperations.DropDownItems.Add(mnuInvoice);

        // Hệ thống
        _mnuSystem.DropDownItems.Add(mnuChangePassword);
        _mnuSystem.DropDownItems.Add(new ToolStripSeparator());
        _mnuSystem.DropDownItems.Add(mnuLogout);

        // Add lên menustrip theo thứ tự mới
        menuStrip1.Items.AddRange(new ToolStripItem[]
        {
            _mnuOverview,
            _mnuCatalog,
            _mnuOperations,
            _mnuSystem
        });
    }

    private void ApplyPermissions()
    {
        // Admin: full quyền
        if (AppSession.HasRole(Roles.Admin))
        {
            EnableAllMainMenus(true);
            return;
        }

        // Receptionist: Booking/Customer/Room/RoomType/Service/Dashboard
        if (AppSession.HasRole(Roles.Receptionist))
        {
            EnableAllMainMenus(false);

            mnuDashboard.Enabled = true;
            mnuCustomer.Enabled = true;
            mnuBooking.Enabled = true;
            mnuRoom.Enabled = true;
            mnuRoomType.Enabled = true;
            mnuService.Enabled = true;

            mnuInvoice.Enabled = false;
            return;
        }

        // Accountant: Invoice + Dashboard
        if (AppSession.HasRole(Roles.Accountant))
        {
            EnableAllMainMenus(false);

            mnuDashboard.Enabled = true;
            mnuInvoice.Enabled = true;

            return;
        }

        // Unknown role => safe default
        EnableAllMainMenus(false);
        mnuDashboard.Enabled = true;
    }

    private void EnableAllMainMenus(bool enabled)
    {
        mnuDashboard.Enabled = enabled;
        mnuRoomType.Enabled = enabled;
        mnuRoom.Enabled = enabled;
        mnuCustomer.Enabled = enabled;
        mnuService.Enabled = enabled;
        mnuBooking.Enabled = enabled;
        mnuInvoice.Enabled = enabled;

        // Nếu bạn muốn: System menu luôn bật (đổi MK/đăng xuất),
        // thì có thể không set enabled cho mnuChangePassword/mnuLogout ở đây.
        // Hiện tại giữ nguyên theo đúng logic cũ của bạn.
    }

    private void OpenChild<T>() where T : Form
    {
        // Nếu form đã mở thì active lại
        var existed = MdiChildren.FirstOrDefault(f => f is T);
        if (existed != null)
        {
            existed.Activate();
            return;
        }

        // Lấy form từ DI container
        var f = _sp.GetRequiredService<T>();
        f.MdiParent = this;
        f.WindowState = FormWindowState.Maximized;
        f.Show();
    }

    // Menu click handlers (giữ nguyên)
    private void mnuDashboard_Click(object? sender, EventArgs e) => OpenChild<F_Dashboard>();
    private void mnuRoomType_Click(object? sender, EventArgs e) => OpenChild<F_RoomType>();
    private void mnuRoom_Click(object? sender, EventArgs e) => OpenChild<F_Room>();
    private void mnuCustomer_Click(object? sender, EventArgs e) => OpenChild<F_Customer>();
    private void mnuService_Click(object? sender, EventArgs e) => OpenChild<F_Service>();
    private void mnuBooking_Click(object? sender, EventArgs e) => OpenChild<F_Booking>();
    private void mnuInvoice_Click(object? sender, EventArgs e) => OpenChild<F_Invoice>();

    private void mnuChangePassword_Click(object? sender, EventArgs e)
    {
        var f = _sp.GetRequiredService<F_ChangePassword>();
        f.ShowDialog();
    }

    private void mnuLogout_Click(object? sender, EventArgs e)
    {
        AppSession.Clear();

        // Trả về Retry để Program.cs quay lại login
        DialogResult = DialogResult.Retry;
        Close();
    }
}
