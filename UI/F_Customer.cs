using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using System.Text.RegularExpressions;
using Application.DTOs;
using Application.Services;
using UI.Helpers;

namespace UI;

public partial class F_Customer : Form
{
    private readonly CustomerService _service;
    private int _selectedId = 0;

    private int _pageIndex = 1;
    private int _pageSize = 10;
    private int _totalPages = 1;

    private Button? _btnPrevPage;
    private Button? _btnNextPage;
    private Label? _lblPageInfo;
    private ComboBox? _cboPageSize;

    // CCCD: 12 số
    private static readonly Regex CccdRegex = new(@"^\d{12}$");
    // SĐT VN đơn giản: 0 + 9 số, hoặc +84 + 9 số
    private static readonly Regex PhoneRegex = new(@"^(0\d{9}|\+84\d{9})$");
    // Email đơn giản
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public F_Customer(CustomerService service)
    {
        InitializeComponent();
        _service = service;
    }

    private async void F_Customer_Load(object sender, EventArgs e)
    {
        InitPagingControls();
        await LoadGridAsync();
    }

    private async Task LoadGridAsync(string? keyword = null)
    {
        var paged = await _service.GetPagedAsync(keyword, null, null, _pageIndex, _pageSize);

        _totalPages = Math.Max(1, paged.TotalPages);
        if (_pageIndex > _totalPages)
        {
            _pageIndex = _totalPages;
            paged = await _service.GetPagedAsync(keyword, null, null, _pageIndex, _pageSize);
        }

        dgv.DataSource = paged.Items.Select(x => new
        {
            x.Id,
            x.FullName,
            IdentityNumber = x.IdentityNumber,
            PhoneNumber = x.PhoneNumber,
            x.Email
        }).ToList();

        UpdatePagingUi();
        _selectedId = 0;
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["Id"].Value);

        txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
        txtCCCD.Text = row.Cells["IdentityNumber"].Value?.ToString() ?? "";
        txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? "";
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
    }

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        _pageIndex = 1;
        await LoadGridAsync(txtSearch.Text.Trim());
    }

    private bool ValidateInput(out string message)
    {
        message = "";

        var name = txtFullName.Text.Trim();
        var cccd = txtCCCD.Text.Trim();
        var phone = txtPhone.Text.Trim();
        var email = txtEmail.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            message = "Họ tên không được để trống.";
            return false;
        }

        if (!CccdRegex.IsMatch(cccd))
        {
            message = "CCCD không hợp lệ (phải đúng 12 chữ số).";
            return false;
        }

        if (!PhoneRegex.IsMatch(phone))
        {
            message = "Số điện thoại không hợp lệ (VD: 090xxxxxxx hoặc +8490xxxxxxx).";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(email) && !EmailRegex.IsMatch(email))
        {
            message = "Email không hợp lệ.";
            return false;
        }

        return true;
    }

    private CustomerDto BuildDto()
    {
        return new CustomerDto
        {
            Id = _selectedId,
            FullName = txtFullName.Text.Trim(),
            IdentityNumber = txtCCCD.Text.Trim(),
            PhoneNumber = txtPhone.Text.Trim(),
            Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
        };
    }

    private async void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (!ValidateInput(out var msg))
            {
                MessageBox.Show(msg, "Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await _service.CreateAsync(BuildDto());

            MessageBox.Show("Thêm khách hàng thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Customer", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (!ValidateInput(out var msg))
            {
                MessageBox.Show(msg, "Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await _service.UpdateAsync(BuildDto());

            MessageBox.Show("Cập nhật khách hàng thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Customer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 dòng để xóa.");
            return;
        }

        if (MessageBox.Show("Xóa khách hàng này?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _service.DeleteAsync(_selectedId);
            MessageBox.Show("Xóa khách hàng thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            // Nếu bị FK (Booking đang dùng Customer) sẽ vào đây
            MessageBox.Show(ex.Message, "Customer", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearInputs();
        _selectedId = 0;
    }

    private void ClearInputs()
    {
        txtFullName.Text = "";
        txtCCCD.Text = "";
        txtPhone.Text = "";
        txtEmail.Text = "";
    }

    private void btnExportExcel_Click(object sender, EventArgs e)
    {
        ExcelExporter.ExportDataGridViewToExcel(dgv, "Customer");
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

