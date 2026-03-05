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

public partial class F_RoomType : Form
{
    private readonly RoomTypeService _service;
    private int _selectedId = 0;

    public F_RoomType(RoomTypeService service)
    {
        InitializeComponent();
        _service = service;
    }

    private async void F_RoomType_Load(object sender, EventArgs e)
    {
        await LoadGridAsync();
    }

    private async Task LoadGridAsync(string? keyword = null)
    {
        var data = await _service.GetAllAsync(keyword);

        dgv.DataSource = data.Select(x => new
        {
            x.Id,
            x.Name,
            x.PricePerNight,
            x.Capacity,
            x.Description
        }).ToList();

        _selectedId = 0;
    }

    private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var row = dgv.Rows[e.RowIndex];
        _selectedId = Convert.ToInt32(row.Cells["Id"].Value);

        txtName.Text = row.Cells["Name"].Value?.ToString() ?? "";
        nudPrice.Value = Convert.ToDecimal(row.Cells["PricePerNight"].Value ?? 0);
        nudCap.Value = Convert.ToDecimal(row.Cells["Capacity"].Value ?? 2);
        txtDesc.Text = row.Cells["Description"].Value?.ToString() ?? "";
    }

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        await LoadGridAsync(txtSearch.Text.Trim());
    }

    private async void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            var name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Tên loại phòng không được để trống.");
                return;
            }

            var dto = new RoomTypeDto
            {
                Name = name,
                PricePerNight = nudPrice.Value,
                Capacity = (int)nudCap.Value,
                Description = string.IsNullOrWhiteSpace(txtDesc.Text) ? null : txtDesc.Text.Trim()
            };

            await _service.CreateAsync(dto);

            MessageBox.Show("Thêm loại phòng thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "RoomType", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            var name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Tên loại phòng không được để trống.");
                return;
            }

            var dto = new RoomTypeDto
            {
                Id = _selectedId,
                Name = name,
                PricePerNight = nudPrice.Value,
                Capacity = (int)nudCap.Value,
                Description = string.IsNullOrWhiteSpace(txtDesc.Text) ? null : txtDesc.Text.Trim()
            };

            await _service.UpdateAsync(dto);

            MessageBox.Show("Cập nhật thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "RoomType", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnDelete_Click(object sender, EventArgs e)
    {
        if (_selectedId == 0)
        {
            MessageBox.Show("Vui lòng chọn 1 dòng để xóa.");
            return;
        }

        if (MessageBox.Show("Xóa loại phòng này?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            await _service.DeleteAsync(_selectedId);
            MessageBox.Show("Xóa thành công!");
            await LoadGridAsync();
            ClearInputs();
        }
        catch (Exception ex)
        {
            // Nếu bị FK (Rooms đang dùng RoomType) sẽ vào đây
            MessageBox.Show(ex.Message, "RoomType", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        nudCap.Value = 2;
        txtDesc.Text = "";
    }
}

