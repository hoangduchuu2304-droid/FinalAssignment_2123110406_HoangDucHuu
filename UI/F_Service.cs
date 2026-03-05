using Application.DTOs;
using Application.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI;

public partial class F_Service : Form
{
    private readonly HotelServiceService _service;
    private int _selectedId = 0;

    public F_Service(HotelServiceService service)
    {
        InitializeComponent();
        _service = service;
    }

    private async void F_Service_Load(object sender, EventArgs e)
    {
        InitActiveCombo();
        await LoadGridAsync();
    }

    private void InitActiveCombo()
    {
        cboActive.Items.Clear();
        cboActive.Items.AddRange(new object[] { "Active", "Inactive" });
        cboActive.SelectedIndex = 0;
        cboActive.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    private bool IsActiveSelected()
        => cboActive.SelectedItem?.ToString() == "Active";

    private async Task LoadGridAsync(string? keyword = null)
    {
        var data = await _service.GetAllAsync(keyword);

        dgv.DataSource = data.Select(x => new
        {
            x.Id,
            x.Name,
            x.UnitPrice,
            x.Unit,
            x.IsActive
        }).ToList();

        _selectedId = 0;
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["Id"].Value);

        txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
        nudPrice.Value = Convert.ToDecimal(row.Cells["UnitPrice"].Value ?? 0);
        txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? "lần";

        var active = Convert.ToBoolean(row.Cells["IsActive"].Value ?? true);
        cboActive.SelectedItem = active ? "Active" : "Inactive";
    }

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        await LoadGridAsync(txtSearch.Text.Trim());
    }

    private ServiceDto BuildDto()
    {
        return new ServiceDto
        {
            Id = _selectedId,
            Name = txtName.Text.Trim(),
            UnitPrice = nudPrice.Value,
            Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "lần" : txtUnit.Text.Trim(),
            IsActive = IsActiveSelected()
        };
    }

    private async void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            var dto = BuildDto();
            dto.Id = 0;

            await _service.CreateAsync(dto);

            MessageBox.Show("Thêm dịch vụ thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Service", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            await _service.UpdateAsync(BuildDto());

            MessageBox.Show("Cập nhật dịch vụ thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Service", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 dòng để xóa.");
            return;
        }

        if (MessageBox.Show("Xóa dịch vụ này?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _service.DeleteAsync(_selectedId);

            MessageBox.Show("Xóa dịch vụ thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            // Nếu bị FK (BookingServices đang dùng Service) sẽ vào đây
            MessageBox.Show(ex.Message, "Service", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearInputs();
        _selectedId = 0;
    }

    private void ClearInputs()
    {
        txtName.Text = "";
        nudPrice.Value = 0;
        txtUnit.Text = "lần";
        cboActive.SelectedIndex = 0;
    }
}
