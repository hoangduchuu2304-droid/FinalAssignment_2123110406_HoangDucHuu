using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using Application.Services;

namespace UI;

public partial class F_Dashboard : Form
{
    private readonly DashboardService _dashboardService;

    public F_Dashboard(DashboardService dashboardService)
    {
        InitializeComponent();
        _dashboardService = dashboardService;
    }

    private async void F_Dashboard_Load(object sender, EventArgs e)
    {
        // default: tháng hiện tại
        var now = DateTime.Today;
        dtFrom.Value = new DateTime(now.Year, now.Month, 1);
        dtTo.Value = now;

        await RefreshDashboardAsync();
    }

    private async Task RefreshDashboardAsync()
    {
        try
        {
            var from = dtFrom.Value.Date;
            var to = dtTo.Value.Date;

            if (to < from)
            {
                MessageBox.Show("Ngày đến phải >= ngày từ.");
                return;
            }

            var s = await _dashboardService.GetSummaryAsync(from, to);

            lblTotalRoomsValue.Text = s.TotalRooms.ToString();
            lblAvailableRoomsValue.Text = s.AvailableRooms.ToString();
            lblOccupiedRoomsValue.Text = s.OccupiedRooms.ToString();

            lblTotalBookingsValue.Text = s.TotalBookings.ToString();
            lblActiveBookingsValue.Text = s.ActiveBookings.ToString();
            lblCompletedBookingsValue.Text = s.CompletedBookings.ToString();
            lblCancelledBookingsValue.Text = s.CancelledBookings.ToString();

            lblTotalInvoicesValue.Text = s.TotalInvoices.ToString();
            lblUnpaidInvoicesValue.Text = s.UnpaidInvoices.ToString();
            lblPaidInvoicesValue.Text = s.PaidInvoices.ToString();

            lblRevenueValue.Text = s.RevenuePaid.ToString("N0") + " VND";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        await RefreshDashboardAsync();
    }
}

