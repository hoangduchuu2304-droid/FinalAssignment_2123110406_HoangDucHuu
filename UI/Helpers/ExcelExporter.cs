using System;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace UI.Helpers;

public static class ExcelExporter
{
    public static void ExportDataGridViewToExcel(DataGridView dgv, string sheetName = "Data")
    {
        if (dgv == null || dgv.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất.");
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"Bookings_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        };

        if (sfd.ShowDialog() != DialogResult.OK) return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(sheetName);

        // Header
        int colIndex = 1;
        foreach (DataGridViewColumn col in dgv.Columns)
        {
            if (!col.Visible) continue;
            ws.Cell(1, colIndex).Value = col.HeaderText;
            ws.Cell(1, colIndex).Style.Font.Bold = true;
            colIndex++;
        }

        // Data
        int rowIndex = 2;
        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.IsNewRow) continue;

            colIndex = 1;
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible) continue;
                ws.Cell(rowIndex, colIndex).Value =
                    row.Cells[col.Index].Value?.ToString() ?? "";
                colIndex++;
            }
            rowIndex++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(sfd.FileName);

        MessageBox.Show("Xuất Excel thành công!");
    }
}
