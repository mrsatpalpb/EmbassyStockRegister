using ClosedXML.Excel;
using EmbassyStockRegister.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EmbassyStockRegister.Services
{
    public class ExcelExportService
    {
        public string ExportStockStatus(List<StockStatusRow> rows, string title = "Stock Status Report")
        {
            var fileName = $"StockStatus_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Stock Status");

            // Title
            ws.Cell(1, 1).Value = "Embassy of India, Reykjavik";
            ws.Range(1, 1, 1, 9).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1A237E");
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;

            ws.Cell(2, 1).Value = title;
            ws.Range(2, 1, 2, 9).Merge();
            ws.Cell(2, 1).Style.Font.Bold = true;
            ws.Cell(2, 1).Style.Font.FontSize = 13;
            ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(2, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#FF9933");
            ws.Cell(2, 1).Style.Font.FontColor = XLColor.White;

            ws.Cell(3, 1).Value = $"Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}";
            ws.Range(3, 1, 3, 9).Merge();
            ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(3, 1).Style.Font.Italic = true;

            // Headers
            int headerRow = 5;
            string[] headers = { "#", "Item Name", "Category", "Barcode", "UOM", "Current Stock", "Min Stock", "Location", "Status" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(headerRow, i + 1).Value = headers[i];
                ws.Cell(headerRow, i + 1).Style.Font.Bold = true;
                ws.Cell(headerRow, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1A237E");
                ws.Cell(headerRow, i + 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(headerRow, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(headerRow, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Data
            int row = headerRow + 1;
            int sno = 1;
            foreach (var r in rows)
            {
                ws.Cell(row, 1).Value = sno++;
                ws.Cell(row, 2).Value = r.ItemName;
                ws.Cell(row, 3).Value = $"{r.Category}{(string.IsNullOrEmpty(r.SubCategory) ? "" : " - " + r.SubCategory)}";
                ws.Cell(row, 4).Value = r.Barcode;
                ws.Cell(row, 5).Value = r.UOM;
                ws.Cell(row, 6).Value = (double)r.CurrentStock;
                ws.Cell(row, 7).Value = (double)r.MinimumStock;
                ws.Cell(row, 8).Value = r.Location;
                ws.Cell(row, 9).Value = r.Status;

                if (r.IsLowStock)
                {
                    ws.Range(row, 1, row, 9).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFCDD2");
                    ws.Cell(row, 9).Style.Font.FontColor = XLColor.Red;
                    ws.Cell(row, 9).Style.Font.Bold = true;
                }
                else
                {
                    if (sno % 2 == 0)
                        ws.Range(row, 1, row, 9).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F5");
                }

                for (int col = 1; col <= 9; col++)
                    ws.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                row++;
            }

            // Auto-fit columns
            ws.Columns().AdjustToContents();

            wb.SaveAs(filePath);
            return filePath;
        }

        public string ExportTransactions(List<TransactionReportRow> rows, string title = "Transaction Report")
        {
            var fileName = $"Transactions_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Transactions");

            // Title
            ws.Cell(1, 1).Value = "Embassy of India, Reykjavik";
            ws.Range(1, 1, 1, 12).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1A237E");
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;

            ws.Cell(2, 1).Value = title;
            ws.Range(2, 1, 2, 12).Merge();
            ws.Cell(2, 1).Style.Font.Bold = true;
            ws.Cell(2, 1).Style.Font.FontSize = 13;
            ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(2, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#FF9933");
            ws.Cell(2, 1).Style.Font.FontColor = XLColor.White;

            ws.Cell(3, 1).Value = $"Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}";
            ws.Range(3, 1, 3, 12).Merge();
            ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(3, 1).Style.Font.Italic = true;

            // Headers
            int headerRow = 5;
            string[] headers = { "#", "Date", "Type", "Item Name", "Category", "Qty", "Unit Price", "Total Price", "Location", "Person", "Invoice No", "Remarks" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(headerRow, i + 1).Value = headers[i];
                ws.Cell(headerRow, i + 1).Style.Font.Bold = true;
                ws.Cell(headerRow, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1A237E");
                ws.Cell(headerRow, i + 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(headerRow, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(headerRow, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Data
            int row = headerRow + 1;
            int sno = 1;
            foreach (var r in rows)
            {
                ws.Cell(row, 1).Value = sno++;
                ws.Cell(row, 2).Value = r.TransactionDate.ToString("dd-MMM-yyyy");
                ws.Cell(row, 3).Value = r.TransactionType;
                ws.Cell(row, 4).Value = r.ItemName;
                ws.Cell(row, 5).Value = r.Category;
                ws.Cell(row, 6).Value = (double)r.Quantity;
                ws.Cell(row, 7).Value = (double)r.UnitPrice;
                ws.Cell(row, 8).Value = (double)r.TotalPrice;
                ws.Cell(row, 9).Value = r.Location;
                ws.Cell(row, 10).Value = r.Person;
                ws.Cell(row, 11).Value = r.InvoiceNo;
                ws.Cell(row, 12).Value = r.Remarks;

                if (r.TransactionType == "IN")
                    ws.Cell(row, 3).Style.Font.FontColor = XLColor.FromHtml("#138808");
                else if (r.TransactionType == "OUT")
                    ws.Cell(row, 3).Style.Font.FontColor = XLColor.Red;

                if (sno % 2 == 0)
                    ws.Range(row, 1, row, 12).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F5");

                for (int col = 1; col <= 12; col++)
                    ws.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                row++;
            }

            // Totals
            if (rows.Count > 0)
            {
                ws.Cell(row, 7).Value = "Total:";
                ws.Cell(row, 7).Style.Font.Bold = true;
                ws.Cell(row, 8).Value = (double)rows.Sum(r => r.TotalPrice);
                ws.Cell(row, 8).Style.Font.Bold = true;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(filePath);
            return filePath;
        }

        public string ExportItems(List<Item> items, string categoryName = "All Items")
        {
            var fileName = $"{categoryName.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Items");

            ws.Cell(1, 1).Value = "Embassy of India, Reykjavik";
            ws.Range(1, 1, 1, 8).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1A237E");
            ws.Cell(1, 1).Style.Font.FontColor = XLColor.White;

            ws.Cell(2, 1).Value = $"Stock Register - {categoryName}";
            ws.Range(2, 1, 2, 8).Merge();
            ws.Cell(2, 1).Style.Font.Bold = true;
            ws.Cell(2, 1).Style.Font.FontSize = 13;
            ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(2, 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#FF9933");
            ws.Cell(2, 1).Style.Font.FontColor = XLColor.White;

            ws.Cell(3, 1).Value = $"Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}";
            ws.Range(3, 1, 3, 8).Merge();
            ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(3, 1).Style.Font.Italic = true;

            int headerRow = 5;
            string[] headers = { "#", "Item Name", "Barcode", "UOM", "Min Stock", "Current Stock", "Status", "Description" };
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(headerRow, i + 1).Value = headers[i];
                ws.Cell(headerRow, i + 1).Style.Font.Bold = true;
                ws.Cell(headerRow, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#1A237E");
                ws.Cell(headerRow, i + 1).Style.Font.FontColor = XLColor.White;
                ws.Cell(headerRow, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            int row = headerRow + 1;
            int sno = 1;
            foreach (var item in items)
            {
                var currentQty = item.Balances?.Sum(b => b.CurrentQty) ?? 0;
                var isLow = currentQty <= item.MinimumStock;

                ws.Cell(row, 1).Value = sno++;
                ws.Cell(row, 2).Value = item.ItemName;
                ws.Cell(row, 3).Value = item.Barcode;
                ws.Cell(row, 4).Value = item.UnitOfMeasure;
                ws.Cell(row, 5).Value = (double)item.MinimumStock;
                ws.Cell(row, 6).Value = (double)currentQty;
                ws.Cell(row, 7).Value = isLow ? "Low Stock" : "OK";
                ws.Cell(row, 8).Value = item.Description;

                if (isLow)
                {
                    ws.Range(row, 1, row, 8).Style.Fill.BackgroundColor = XLColor.FromHtml("#FFCDD2");
                    ws.Cell(row, 7).Style.Font.FontColor = XLColor.Red;
                }
                else if (sno % 2 == 0)
                    ws.Range(row, 1, row, 8).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F5");

                for (int col = 1; col <= 8; col++)
                    ws.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                row++;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(filePath);
            return filePath;
        }
    }
}
