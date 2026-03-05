using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using Application.Services;

namespace UI;

public partial class F_Invoice : Form
{
    private readonly InvoiceService _invoiceService;
    private readonly BookingManager _bookingManager;

    private int _selectedInvoiceId = 0;
    private bool _selectedInvoiceIsPaid = false;

    private bool _loadedOnce = false;
    private bool _isReloading = false;

    public F_Invoice(InvoiceService invoiceService, BookingManager bookingManager)
    {
        InitializeComponent();
        _invoiceService = invoiceService;
        _bookingManager = bookingManager;
    }

    private async void F_Invoice_Load(object sender, EventArgs e)
    {
        InitPaymentMethods();
        nudDiscount.Value = 0;

        await LoadBookingsCompletedNotInvoicedAsync();
        await LoadGridAsync();

        UpdatePayButton();

        _loadedOnce = true;
    }

    // ✅ Mỗi lần quay lại form Invoice (MDI activate) => reload combo + grid ngay
    protected override async void OnActivated(EventArgs e)
    {
        base.OnActivated(e);

        if (!_loadedOnce) return;
        if (_isReloading) return;
        if (!IsHandleCreated) return;

        try
        {
            _isReloading = true;

            await LoadBookingsCompletedNotInvoicedAsync();
            await LoadGridAsync(string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim());

            UpdatePayButton();
        }
        catch
        {
            // tránh popup spam khi Activated
        }
        finally
        {
            _isReloading = false;
        }
    }

    private void InitPaymentMethods()
    {
        cboPaymentMethod.Items.Clear();
        cboPaymentMethod.Items.AddRange(new object[] { "Cash", "Banking", "Card" });
        cboPaymentMethod.SelectedIndex = 0;
        cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    /// <summary>
    /// ✅ Chỉ load Booking đã Completed và CHƯA có hóa đơn
    /// (UI chặn sớm; service vẫn chặn lại lần nữa)
    /// </summary>
    private async Task LoadBookingsCompletedNotInvoicedAsync()
    {
        var bookings = await _bookingManager.GetAllAsync(null);
        var invoices = await _invoiceService.GetAllAsync(null);

        var invoicedBookingIds = invoices.Select(i => i.BookingId).ToHashSet();

        var list = bookings
            .Where(b => b.Status == "Completed" && !invoicedBookingIds.Contains(b.Id))
            .OrderByDescending(b => b.CreatedAt)
            .ToList();

        // giữ selection cũ nếu còn
        int? selectedId = null;
        if (cboBooking.SelectedValue != null && int.TryParse(cboBooking.SelectedValue.ToString(), out var sid))
            selectedId = sid;

        cboBooking.DataSource = null;
        cboBooking.DataSource = list;
        cboBooking.DisplayMember = "BookingCode";
        cboBooking.ValueMember = "Id";
        cboBooking.DropDownStyle = ComboBoxStyle.DropDownList;

        if (selectedId.HasValue && list.Any(x => x.Id == selectedId.Value))
            cboBooking.SelectedValue = selectedId.Value;
        else if (list.Count > 0)
            cboBooking.SelectedIndex = 0;
    }

    private async Task LoadGridAsync(string? keyword = null)
    {
        var list = await _invoiceService.GetAllAsync(keyword);

        dgv.DataSource = null;
        dgv.DataSource = list.Select(x => new
        {
            x.Id,
            x.InvoiceCode,
            x.BookingId,
            x.BookingCode,
            x.RoomNumber,
            x.CustomerName,
            x.RoomAmount,
            x.ServiceAmount,
            x.Discount,
            x.TotalAmount,
            x.IsPaid,
            x.PaidAt,
            x.PaymentMethod,
            x.CreatedAt
        }).ToList();

        _selectedInvoiceId = 0;
        _selectedInvoiceIsPaid = false;

        txtInvoiceCode.Text = "";
        lblPaidValue.Text = "-";
        lblPaidAtValue.Text = "-";

        UpdatePayButton();
    }

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        await LoadGridAsync(txtSearch.Text.Trim());
    }

    private async void btnCreate_Click(object sender, EventArgs e)
    {
        try
        {
            if (cboBooking.SelectedItem == null || cboBooking.SelectedValue == null)
            {
                MessageBox.Show("Không có Booking Completed hợp lệ để tạo hóa đơn (hoặc đã tạo hết).");
                return;
            }

            var bookingId = (int)cboBooking.SelectedValue;
            var discount = nudDiscount.Value;

            // ✅ double-check: đảm bảo booking ở trạng thái Completed (chặt nghiệp vụ)
            var allBookings = await _bookingManager.GetAllAsync(null);
            var booking = allBookings.FirstOrDefault(b => b.Id == bookingId);
            if (booking == null)
            {
                MessageBox.Show("Booking không tồn tại.");
                return;
            }
            if (booking.Status != "Completed")
            {
                MessageBox.Show("Chỉ tạo hóa đơn khi booking đã hoàn tất (Completed).");
                return;
            }

            await _invoiceService.CreateFromBookingAsync(bookingId, discount);

            MessageBox.Show("Tạo hóa đơn thành công!");
            nudDiscount.Value = 0;

            await LoadBookingsCompletedNotInvoicedAsync();
            await LoadGridAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnPay_Click(object sender, EventArgs e)
    {
        if (_selectedInvoiceId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 hóa đơn để thanh toán.");
            return;
        }

        if (_selectedInvoiceIsPaid)
        {
            MessageBox.Show("Hóa đơn này đã thanh toán.");
            return;
        }

        if (MessageBox.Show("Xác nhận thanh toán hóa đơn này?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            var method = cboPaymentMethod.SelectedItem?.ToString() ?? "Cash";
            await _invoiceService.PayAsync(_selectedInvoiceId, method);

            MessageBox.Show("Thanh toán thành công!");

            // ✅ reload lại grid + combo để trạng thái Paid lên ngay
            await LoadBookingsCompletedNotInvoicedAsync();
            await LoadGridAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        _selectedInvoiceId = 0;
        _selectedInvoiceIsPaid = false;

        txtInvoiceCode.Text = "";
        txtSearch.Text = "";
        nudDiscount.Value = 0;

        lblPaidValue.Text = "-";
        lblPaidAtValue.Text = "-";

        if (cboPaymentMethod.Items.Count > 0)
            cboPaymentMethod.SelectedIndex = 0;

        UpdatePayButton();
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv.Rows[e.RowIndex];
        _selectedInvoiceId = Convert.ToInt32(row.Cells["Id"].Value);

        txtInvoiceCode.Text = row.Cells["InvoiceCode"].Value?.ToString() ?? "";

        var isPaid = Convert.ToBoolean(row.Cells["IsPaid"].Value ?? false);
        _selectedInvoiceIsPaid = isPaid;

        lblPaidValue.Text = isPaid ? "Paid" : "Unpaid";

        var paidAt = row.Cells["PaidAt"].Value?.ToString();
        lblPaidAtValue.Text = string.IsNullOrWhiteSpace(paidAt) ? "-" : paidAt;

        var method = row.Cells["PaymentMethod"].Value?.ToString() ?? "Cash";
        if (cboPaymentMethod.Items.Contains(method))
            cboPaymentMethod.SelectedItem = method;
        else
            cboPaymentMethod.SelectedIndex = 0;

        UpdatePayButton();
    }

    private void UpdatePayButton()
    {
        // ✅ Chỉ cho Pay khi đã chọn invoice và invoice chưa paid
        btnPay.Enabled = _selectedInvoiceId > 0 && !_selectedInvoiceIsPaid;
    }
}
