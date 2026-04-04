using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.Helpers;

using Application.Services;

namespace UI;

public partial class F_Booking : Form
{
    private readonly BookingManager _bookingManager;
    private readonly RoomService _roomService;
    private readonly CustomerService _customerService;

    private int _selectedBookingId = 0;
    private int? _selectedRoomId = null;

    private bool _loadedOnce = false;
    private bool _isReloading = false;

    private int _pageIndex = 1;
    private int _pageSize = 10;
    private int _totalPages = 1;

    private Button? _btnPrevPage;
    private Button? _btnNextPage;
    private Label? _lblPageInfo;
    private ComboBox? _cboPageSize;

    private ComboBox? _cboFilterStatus;
    private DateTimePicker? _dtFilterFrom;
    private DateTimePicker? _dtFilterTo;

    public F_Booking(BookingManager bookingManager, RoomService roomService, CustomerService customerService)
    {
        InitializeComponent();
        _bookingManager = bookingManager;
        _roomService = roomService;
        _customerService = customerService;
    }

    private async void F_Booking_Load(object sender, EventArgs e)
    {
        dtCheckIn.Value = DateTime.Today;
        dtCheckOut.Value = DateTime.Today.AddDays(1);
        InitPagingControls();

        await ReloadLookupsAsync(includeRoomId: null);
        await LoadGridAsync();

        _loadedOnce = true;

        UpdateButtonsByStatus("-");
    }

    // ✅ Mỗi lần quay lại Form Booking (từ Room/RoomType/Customer) => reload lookups
    protected override async void OnActivated(EventArgs e)
    {
        base.OnActivated(e);

        if (!_loadedOnce) return;
        if (_isReloading) return;

        try
        {
            _isReloading = true;

            // Nếu đang chọn 1 booking (phòng có thể occupied) thì include để combo vẫn hiển thị đúng
            await ReloadLookupsAsync(includeRoomId: _selectedRoomId);
        }
        catch
        {
            // tránh popup ở Activated
        }
        finally
        {
            _isReloading = false;
        }
    }

    private async Task ReloadLookupsAsync(int? includeRoomId)
    {
        await LoadCustomersAsync();
        await LoadRoomsAsync(includeRoomId);
    }

    private async Task LoadCustomersAsync()
    {
        var customers = await _customerService.GetAllAsync(null);

        cboCustomer.DataSource = null;
        cboCustomer.DisplayMember = "FullName";
        cboCustomer.ValueMember = "Id";
        cboCustomer.DataSource = customers;

        cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    private async Task LoadRoomsAsync(int? includeRoomId)
    {
        var rooms = await _roomService.GetAllAsync(null);

        // ✅ chỉ cho chọn Available
        // ✅ nhưng nếu click booking có phòng không Available thì vẫn phải hiển thị room đó
        var filtered = rooms
            .Where(r => r.Status == RoomStatuses.Available || (includeRoomId.HasValue && r.Id == includeRoomId.Value))
            .OrderBy(r => r.RoomNumber)
            .ToList();

        cboRoom.DataSource = null;
        cboRoom.DisplayMember = "RoomNumber";
        cboRoom.ValueMember = "Id";
        cboRoom.DataSource = filtered;

        cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    private async Task LoadGridAsync(string? keyword = null)
    {
        var filterStatus = _cboFilterStatus?.SelectedItem?.ToString();
        if (string.Equals(filterStatus, "Tất cả", StringComparison.OrdinalIgnoreCase))
            filterStatus = null;

        var fromDate = _dtFilterFrom?.Value.Date;
        var toDate = _dtFilterTo?.Value.Date;

        var paged = await _bookingManager.GetPagedAsync(keyword, filterStatus, fromDate, toDate, _pageIndex, _pageSize);

        _totalPages = Math.Max(1, paged.TotalPages);
        if (_pageIndex > _totalPages)
        {
            _pageIndex = _totalPages;
            paged = await _bookingManager.GetPagedAsync(keyword, filterStatus, fromDate, toDate, _pageIndex, _pageSize);
        }

        var bookings = paged.Items;

        var customers = await _customerService.GetAllAsync(null);
        var rooms = await _roomService.GetAllAsync(null);

        var customerMap = customers.ToDictionary(x => x.Id, x => x.FullName);
        var roomMap = rooms.ToDictionary(x => x.Id, x => x.RoomNumber);

        dgv.DataSource = bookings
            .Select(b => new
            {
                b.Id,
                b.BookingCode,
                CustomerName = customerMap.TryGetValue(b.CustomerId, out var cn) ? cn : $"Customer#{b.CustomerId}",
                RoomNumber = roomMap.TryGetValue(b.RoomId, out var rn) ? rn : $"Room#{b.RoomId}",
                b.CheckIn,
                b.CheckOut,
                b.Status,
                b.CreatedAt
            })
            .OrderByDescending(x => x.CreatedAt)
            .ToList();

        UpdatePagingUi();

        // reset chọn
        _selectedBookingId = 0;
        _selectedRoomId = null;
        txtBookingCode.Text = "";
        lblStatusValue.Text = "-";
        UpdateButtonsByStatus("-");
    }

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        _pageIndex = 1;
        await LoadGridAsync(txtSearch.Text.Trim());
    }

    private async void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(cboCustomer.SelectedValue?.ToString(), out var customerId))
            {
                MessageBox.Show("Khách hàng không hợp lệ.");
                return;
            }

            if (!int.TryParse(cboRoom.SelectedValue?.ToString(), out var roomId))
            {
                MessageBox.Show("Phòng không hợp lệ.");
                return;
            }
            var checkIn = dtCheckIn.Value.Date;
            var checkOut = dtCheckOut.Value.Date;

            if (checkOut <= checkIn)
            {
                MessageBox.Show("CheckOut phải sau CheckIn.");
                return;
            }

            if (AppSession.UserId <= 0)
            {
                MessageBox.Show("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");
                return;
            }

            // ✅ Create = Reserved (không chiếm phòng)
            await _bookingManager.CreateAsync(customerId, roomId, checkIn, checkOut, AppSession.UserId);

            MessageBox.Show("Tạo booking thành công! (Trạng thái: Reserved)");

            await ReloadLookupsAsync(includeRoomId: null);
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Booking", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ✅ NEW: Check In
    private async void btnCheckIn_Click(object sender, EventArgs e)
    {
        if (_selectedBookingId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 booking để check-in.");
            return;
        }

        if (MessageBox.Show("Thực hiện check-in cho booking này?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _bookingManager.CheckInAsync(_selectedBookingId);

            MessageBox.Show("Check-in thành công! (Phòng đã chuyển sang Occupied)");

            // Sau check-in: phòng không còn Available => reload rooms kèm phòng đó để vẫn hiển thị
            await ReloadLookupsAsync(includeRoomId: _selectedRoomId);
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Booking", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnComplete_Click(object sender, EventArgs e)
    {
        if (_selectedBookingId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 booking để hoàn tất (checkout).");
            return;
        }

        if (MessageBox.Show("Hoàn tất booking này (trả phòng)?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _bookingManager.CompleteAsync(_selectedBookingId);

            MessageBox.Show("Đã hoàn tất booking! (Phòng trở lại Available)");

            await ReloadLookupsAsync(includeRoomId: null);
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Booking", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnCancel_Click(object sender, EventArgs e)
    {
        if (_selectedBookingId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 booking để hủy.");
            return;
        }

        if (MessageBox.Show("Hủy booking này?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _bookingManager.CancelAsync(_selectedBookingId);

            MessageBox.Show("Đã hủy booking!");

            await ReloadLookupsAsync(includeRoomId: null);
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Booking", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv.Rows[e.RowIndex];
        _selectedBookingId = Convert.ToInt32(row.Cells["Id"].Value);

        var bookingCode = row.Cells["BookingCode"].Value?.ToString() ?? "";
        var customerName = row.Cells["CustomerName"].Value?.ToString() ?? "";
        var roomNumber = row.Cells["RoomNumber"].Value?.ToString() ?? "";
        var status = row.Cells["Status"].Value?.ToString() ?? "-";

        txtBookingCode.Text = bookingCode;
        lblStatusValue.Text = status;
        UpdateButtonsByStatus(status);

        if (DateTime.TryParse(row.Cells["CheckIn"].Value?.ToString(), out var cin))
            dtCheckIn.Value = cin.Date;
        if (DateTime.TryParse(row.Cells["CheckOut"].Value?.ToString(), out var cout))
            dtCheckOut.Value = cout.Date;

        // set customer theo FullName
        for (int i = 0; i < cboCustomer.Items.Count; i++)
        {
            var item = cboCustomer.Items[i];
            if (item == null) continue;

            var prop = item.GetType().GetProperty("FullName");
            if (prop != null && (prop.GetValue(item)?.ToString() ?? "") == customerName)
            {
                cboCustomer.SelectedIndex = i;
                break;
            }
        }

        // tìm roomId theo RoomNumber để include nó vào combo (nếu đang Occupied)
        var roomsAll = await _roomService.GetAllAsync(null);
        var picked = roomsAll.FirstOrDefault(r => r.RoomNumber == roomNumber);
        _selectedRoomId = picked?.Id;

        await LoadRoomsAsync(includeRoomId: _selectedRoomId);

        // set room theo RoomNumber
        for (int i = 0; i < cboRoom.Items.Count; i++)
        {
            var item = cboRoom.Items[i];
            if (item == null) continue;

            var prop = item.GetType().GetProperty("RoomNumber");
            if (prop != null && (prop.GetValue(item)?.ToString() ?? "") == roomNumber)
            {
                cboRoom.SelectedIndex = i;
                break;
            }
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearInputs();
        _selectedBookingId = 0;
        _selectedRoomId = null;
        UpdateButtonsByStatus("-");
    }

    private void ClearInputs()
    {
        txtSearch.Text = "";
        txtBookingCode.Text = "";
        lblStatusValue.Text = "-";
        dtCheckIn.Value = DateTime.Today;
        dtCheckOut.Value = DateTime.Today.AddDays(1);

        if (cboCustomer.Items.Count > 0) cboCustomer.SelectedIndex = 0;
        if (cboRoom.Items.Count > 0) cboRoom.SelectedIndex = 0;
    }

    private void UpdateButtonsByStatus(string status)
    {
        // Reserved -> CheckIn
        // CheckedIn -> Complete
        // Completed -> disable all actions
        // Cancelled -> disable (hoặc cho phép tạo lại? thường disable)

        btnCheckIn.Enabled = status == "Reserved";
        btnComplete.Enabled = status == "CheckedIn";
        btnCancel.Enabled = status == "Reserved" || status == "CheckedIn";
    }
    private void btnExportExcel_Click(object sender, EventArgs e)
    {
        ExcelExporter.ExportDataGridViewToExcel(dgv, "Bookings");
    }

    private void InitPagingControls()
    {
        _cboFilterStatus = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(460, 15),
            Size = new Size(120, 23)
        };
        _cboFilterStatus.Items.AddRange(new object[]
        {
            "Tất cả",
            BookingStatuses.Reserved,
            BookingStatuses.CheckedIn,
            BookingStatuses.Completed,
            BookingStatuses.Cancelled
        });
        _cboFilterStatus.SelectedIndex = 0;
        _cboFilterStatus.SelectedIndexChanged += async (_, __) =>
        {
            _pageIndex = 1;
            await LoadGridAsync(txtSearch.Text.Trim());
        };

        _dtFilterFrom = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Location = new Point(590, 15),
            Size = new Size(100, 23),
            Value = DateTime.Today.AddMonths(-1)
        };
        _dtFilterFrom.ValueChanged += async (_, __) =>
        {
            _pageIndex = 1;
            await LoadGridAsync(txtSearch.Text.Trim());
        };

        _dtFilterTo = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            Location = new Point(700, 15),
            Size = new Size(100, 23),
            Value = DateTime.Today
        };
        _dtFilterTo.ValueChanged += async (_, __) =>
        {
            _pageIndex = 1;
            await LoadGridAsync(txtSearch.Text.Trim());
        };

        _cboPageSize = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(810, 15),
            Size = new Size(70, 23)
        };
        _cboPageSize.Items.AddRange(new object[] { "10", "20", "50" });
        _cboPageSize.SelectedIndex = 0;
        _cboPageSize.SelectedIndexChanged += async (_, __) =>
        {
            if (int.TryParse(_cboPageSize?.SelectedItem?.ToString(), out var size))
                _pageSize = size;

            _pageIndex = 1;
            await LoadGridAsync(txtSearch.Text.Trim());
        };

        _btnPrevPage = new Button
        {
            Text = "<",
            Size = new Size(40, 25),
            Location = new Point(1030, 15)
        };
        _btnPrevPage.Click += async (_, __) =>
        {
            if (_pageIndex <= 1) return;
            _pageIndex--;
            await LoadGridAsync(txtSearch.Text.Trim());
        };

        _btnNextPage = new Button
        {
            Text = ">",
            Size = new Size(40, 25),
            Location = new Point(1140, 15)
        };
        _btnNextPage.Click += async (_, __) =>
        {
            if (_pageIndex >= _totalPages) return;
            _pageIndex++;
            await LoadGridAsync(txtSearch.Text.Trim());
        };

        _lblPageInfo = new Label
        {
            AutoSize = true,
            Location = new Point(1080, 20),
            Text = "1/1"
        };

        Controls.Add(_cboFilterStatus);
        Controls.Add(_dtFilterFrom);
        Controls.Add(_dtFilterTo);
        Controls.Add(_cboPageSize);
        Controls.Add(_btnPrevPage);
        Controls.Add(_lblPageInfo);
        Controls.Add(_btnNextPage);
    }

    private void UpdatePagingUi()
    {
        if (_lblPageInfo != null)
            _lblPageInfo.Text = $"{_pageIndex}/{_totalPages}";

        if (_btnPrevPage != null)
            _btnPrevPage.Enabled = _pageIndex > 1;

        if (_btnNextPage != null)
            _btnNextPage.Enabled = _pageIndex < _totalPages;
    }

}
