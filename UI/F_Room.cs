using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using UI.Helpers;

using Application.DTOs;
using Application.Services;

namespace UI;

public partial class F_Room : Form
{
    private readonly RoomService _roomService;
    private readonly RoomTypeService _roomTypeService;

    private int _selectedId = 0;

    private bool _loadedOnce = false;
    private bool _isReloading = false;

    private int _pageIndex = 1;
    private int _pageSize = 10;
    private int _totalPages = 1;

    private Button? _btnPrevPage;
    private Button? _btnNextPage;
    private Label? _lblPageInfo;
    private ComboBox? _cboPageSize;

    public F_Room(RoomService roomService, RoomTypeService roomTypeService)
    {
        InitializeComponent();
        _roomService = roomService;
        _roomTypeService = roomTypeService;

        // ✅ Khi quay lại form (MDI Activate) thì reload lại dữ liệu
        this.Activated += F_Room_Activated;
    }

    private async void F_Room_Load(object sender, EventArgs e)
    {
        InitStatusCombo();
        InitPagingControls();

        await LoadRoomTypesAsync();   // combo RoomType
        await LoadGridAsync();        // grid Rooms

        _loadedOnce = true;
    }

    // ✅ Mỗi lần form được kích hoạt lại (quay từ Booking/RoomType/Customer...) sẽ reload combo + grid
    private async void F_Room_Activated(object? sender, EventArgs e)
    {
        if (!_loadedOnce) return;
        if (_isReloading) return;
        if (!IsHandleCreated) return;

        try
        {
            _isReloading = true;

            await LoadRoomTypesAsync(keepSelection: true);

            // ✅ FIX QUAN TRỌNG: reload grid rooms để thấy status mới ngay
            var keyword = txtSearch.Text.Trim();
            await LoadGridAsync(string.IsNullOrWhiteSpace(keyword) ? null : keyword);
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

    private void InitStatusCombo()
    {
        cboStatus.Items.Clear();
        cboStatus.Items.AddRange(new object[] { RoomStatuses.Available, RoomStatuses.Occupied, RoomStatuses.Maintenance });
        cboStatus.SelectedIndex = 0;
        cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    /// <summary>
    /// ✅ Reload RoomType combo, có thể giữ lại lựa chọn hiện tại.
    /// </summary>
    private async Task LoadRoomTypesAsync(bool keepSelection = false)
    {
        int? selectedId = null;

        if (keepSelection && cboRoomType.SelectedValue != null
            && int.TryParse(cboRoomType.SelectedValue.ToString(), out var id))
        {
            selectedId = id;
        }

        var types = await _roomTypeService.GetAllAsync(null);

        // ✅ reset datasource để combo refresh
        cboRoomType.DataSource = null;
        cboRoomType.DisplayMember = "Name";
        cboRoomType.ValueMember = "Id";
        cboRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboRoomType.DataSource = types;

        // restore selection
        if (selectedId.HasValue && types.Any(x => x.Id == selectedId.Value))
            cboRoomType.SelectedValue = selectedId.Value;
        else if (types.Count > 0)
            cboRoomType.SelectedIndex = 0;
    }

    private async Task LoadGridAsync(string? keyword = null)
    {
        var paged = await _roomService.GetPagedAsync(keyword, null, _pageIndex, _pageSize);

        _totalPages = Math.Max(1, paged.TotalPages);
        if (_pageIndex > _totalPages)
        {
            _pageIndex = _totalPages;
            paged = await _roomService.GetPagedAsync(keyword, null, _pageIndex, _pageSize);
        }

        dgv.DataSource = null; // ✅ reset để refresh chắc chắn
        dgv.DataSource = paged.Items.Select(r => new
        {
            r.Id,
            r.RoomNumber,
            RoomType = r.RoomTypeName,
            r.Status,
            r.Note
        }).ToList();

        UpdatePagingUi();
        _selectedId = 0;
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["Id"].Value);

        txtRoomNumber.Text = row.Cells["RoomNumber"].Value?.ToString() ?? "";
        txtNote.Text = row.Cells["Note"].Value?.ToString() ?? "";

        var status = row.Cells["Status"].Value?.ToString() ?? RoomStatuses.Available;
        cboStatus.SelectedItem = status;

        // set RoomType theo text hiển thị
        var roomTypeName = row.Cells["RoomType"].Value?.ToString() ?? "";
        for (int i = 0; i < cboRoomType.Items.Count; i++)
        {
            var item = cboRoomType.Items[i];
            if (item == null) continue;

            var nameProp = item.GetType().GetProperty("Name");
            if (nameProp != null && (nameProp.GetValue(item)?.ToString() ?? "") == roomTypeName)
            {
                cboRoomType.SelectedIndex = i;
                break;
            }
        }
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
            var roomNumber = txtRoomNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                MessageBox.Show("Số/Tên phòng không được để trống.");
                return;
            }

            if (cboRoomType.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng.");
                return;
            }

            if (!int.TryParse(cboRoomType.SelectedValue.ToString(), out int roomTypeId))
            {
                MessageBox.Show("Loại phòng không hợp lệ.");
                return;
            }

            var dto = new RoomDto
            {
                RoomNumber = roomNumber,
                RoomTypeId = roomTypeId,
                Status = cboStatus.SelectedItem?.ToString() ?? "Available",
                Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim()
            };

            await _roomService.CreateAsync(dto);

            MessageBox.Show("Thêm phòng thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Room", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnUpdate_Click(object sender, EventArgs e)
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 dòng để sửa.");
            return;
        }

        try
        {
            var roomNumber = txtRoomNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                MessageBox.Show("Số/Tên phòng không được để trống.");
                return;
            }

            if (cboRoomType.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng.");
                return;
            }

            if (!int.TryParse(cboRoomType.SelectedValue.ToString(), out int roomTypeId))
            {
                MessageBox.Show("Loại phòng không hợp lệ.");
                return;
            }

            var dto = new RoomDto
            {
                Id = _selectedId,
                RoomNumber = roomNumber,
                RoomTypeId = roomTypeId,
                Status = cboStatus.SelectedItem?.ToString() ?? "Available",
                Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim()
            };

            await _roomService.UpdateAsync(dto);

            MessageBox.Show("Cập nhật phòng thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Room", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 dòng để xóa.");
            return;
        }

        if (MessageBox.Show("Xóa phòng này?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _roomService.DeleteAsync(_selectedId);
            MessageBox.Show("Xóa phòng thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Room",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private async void btnClear_Click(object sender, EventArgs e)
    {
        ClearInputs();
        _selectedId = 0;

        // ✅ clear xong thì reload lại grid + combo
        await LoadRoomTypesAsync(keepSelection: false);
        await LoadGridAsync();
    }

    private void ClearInputs()
    {
        txtRoomNumber.Text = "";
        txtNote.Text = "";
        if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
        if (cboRoomType.Items.Count > 0) cboRoomType.SelectedIndex = 0;
    }
    private void btnExportExcel_Click(object sender, EventArgs e)
    {
        ExcelExporter.ExportDataGridViewToExcel(dgv, "Rooms");
    }

    private void InitPagingControls()
    {
        _cboPageSize = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(740, 15),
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
            Location = new Point(820, 15)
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
            Location = new Point(930, 15)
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
            Location = new Point(870, 20),
            Text = "1/1"
        };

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
