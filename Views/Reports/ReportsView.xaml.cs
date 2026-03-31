using EmbassyStockRegister.Data;
using EmbassyStockRegister.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace EmbassyStockRegister.Views.Reports
{
    public partial class ReportsView : UserControl
    {
        private readonly ReportService _reportService = new();
        private readonly ExcelExportService _excelService = new();
        private string _currentReportType = "StockStatus";
        private List<StockStatusRow> _stockRows = new();
        private List<TransactionReportRow> _txnRows = new();

        // Helper category item for ComboBox binding
        private class CategoryItem
        {
            public int CategoryID { get; set; }
            public string DisplayName { get; set; } = string.Empty;
        }

        public ReportsView()
        {
            InitializeComponent();
            txtReportDate.Text = DateTime.Now.ToString("dd MMM yyyy");
            Loaded += ReportsView_Loaded;
        }

        private async void ReportsView_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadFiltersAsync();
            // Default dates
            dpFrom.SelectedDate = DateTime.Today.AddMonths(-1);
            dpTo.SelectedDate = DateTime.Today;
        }

        private async Task LoadFiltersAsync()
        {
            using var db = new AppDbContext();

            // Categories
            var categories = await db.Categories.ToListAsync();
            var catList = new List<CategoryItem> { new CategoryItem { CategoryID = 0, DisplayName = "All Registers" } };
            catList.AddRange(categories.Select(c => new CategoryItem
            {
                CategoryID = c.CategoryID,
                DisplayName = string.IsNullOrEmpty(c.SubCategory) ? c.CategoryName : $"{c.CategoryName} — {c.SubCategory}"
            }));
            cmbCategory.ItemsSource = catList;
            cmbCategory.SelectedIndex = 0;

            // Persons
            var persons = await db.Persons.Where(p => p.IsActive).OrderBy(p => p.FullName).ToListAsync();
            cmbPersonFilter.ItemsSource = persons;
            if (persons.Any()) cmbPersonFilter.SelectedIndex = 0;

            // Locations
            var locations = await db.Locations.Where(l => l.IsActive).OrderBy(l => l.LocationName).ToListAsync();
            cmbLocationFilter.ItemsSource = locations;
            if (locations.Any()) cmbLocationFilter.SelectedIndex = 0;
        }

        private void CmbReportType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbReportType.SelectedItem is not ComboBoxItem selected) return;
            _currentReportType = selected.Tag?.ToString() ?? "StockStatus";

            // Show/hide person or location filter
            bool isPersonWise = _currentReportType == "PersonWise";
            bool isLocationWise = _currentReportType == "LocationWise";

            if (lblPersonFilter != null)
            {
                lblPersonFilter.Visibility = isPersonWise ? Visibility.Visible : Visibility.Collapsed;
                cmbPersonFilter.Visibility = isPersonWise ? Visibility.Visible : Visibility.Collapsed;
                lblLocationFilter.Visibility = isLocationWise ? Visibility.Visible : Visibility.Collapsed;
                cmbLocationFilter.Visibility = isLocationWise ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private async void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            await GenerateReportAsync();
        }

        private async Task GenerateReportAsync()
        {
            LoadingPanel.Visibility = Visibility.Visible;
            StockStatusGrid.Visibility = Visibility.Collapsed;
            TransactionGrid.Visibility = Visibility.Collapsed;
            NoResultsPanel.Visibility = Visibility.Collapsed;
            ResultCountBadge.Visibility = Visibility.Collapsed;
            btnExportExcel.IsEnabled = false;
            btnPrint.IsEnabled = false;

            try
            {
                int? categoryId = (cmbCategory.SelectedValue is int cid && cid > 0) ? cid : null;
                DateTime? fromDate = dpFrom.SelectedDate;
                DateTime? toDate = dpTo.SelectedDate;

                switch (_currentReportType)
                {
                    case "StockStatus":
                        _stockRows = await _reportService.GetStockStatusAsync(categoryId);
                        ShowStockGrid(_stockRows, "Stock Status Report");
                        break;

                    case "Shortage":
                        _stockRows = await _reportService.GetShortageReportAsync();
                        if (categoryId.HasValue)
                            _stockRows = _stockRows.Where(r => true).ToList(); // already filtered in service
                        ShowStockGrid(_stockRows, "Shortage / Reorder Report");
                        break;

                    case "Transactions":
                        _txnRows = await _reportService.GetTransactionHistoryAsync(fromDate, toDate, categoryId);
                        ShowTransactionGrid(_txnRows, "Transaction History");
                        break;

                    case "PersonWise":
                        if (cmbPersonFilter.SelectedValue is int personId)
                        {
                            _txnRows = await _reportService.GetPersonWiseReportAsync(personId, fromDate, toDate);
                            ShowTransactionGrid(_txnRows, "Person-wise Issued Items");
                        }
                        break;

                    case "LocationWise":
                        if (cmbLocationFilter.SelectedValue is int locationId)
                        {
                            _txnRows = await _reportService.GetLocationWiseReportAsync(locationId, fromDate, toDate);
                            ShowTransactionGrid(_txnRows, "Location-wise Stock Movements");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void ShowStockGrid(List<StockStatusRow> rows, string reportName)
        {
            if (!rows.Any())
            {
                NoResultsPanel.Visibility = Visibility.Visible;
                txtFooterStatus.Text = "No data found for selected filters.";
                return;
            }

            StockStatusGrid.ItemsSource = rows;
            StockStatusGrid.Visibility = Visibility.Visible;
            int lowCount = rows.Count(r => r.IsLowStock);
            txtResultCount.Text = $"{rows.Count} Items";
            ResultCountBadge.Visibility = Visibility.Visible;
            txtFooterStatus.Text = $"{reportName} — {rows.Count} Items | {lowCount} Low Stock";
            btnExportExcel.IsEnabled = true;
            btnPrint.IsEnabled = true;
        }

        private void ShowTransactionGrid(List<TransactionReportRow> rows, string reportName)
        {
            if (!rows.Any())
            {
                NoResultsPanel.Visibility = Visibility.Visible;
                txtFooterStatus.Text = "No transactions found for selected filters.";
                return;
            }

            TransactionGrid.ItemsSource = rows;
            TransactionGrid.Visibility = Visibility.Visible;
            decimal totalValue = rows.Sum(r => r.TotalPrice);
            txtResultCount.Text = $"{rows.Count} Records";
            ResultCountBadge.Visibility = Visibility.Visible;
            txtFooterStatus.Text = $"{reportName} — {rows.Count} Records | Total Value: ISK {totalValue:N2}";
            btnExportExcel.IsEnabled = true;
            btnPrint.IsEnabled = true;
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            cmbReportType.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            dpFrom.SelectedDate = DateTime.Today.AddMonths(-1);
            dpTo.SelectedDate = DateTime.Today;
            StockStatusGrid.Visibility = Visibility.Collapsed;
            TransactionGrid.Visibility = Visibility.Collapsed;
            NoResultsPanel.Visibility = Visibility.Visible;
            ResultCountBadge.Visibility = Visibility.Collapsed;
            btnExportExcel.IsEnabled = false;
            btnPrint.IsEnabled = false;
            txtFooterStatus.Text = "Select a report type and click Generate Report";
            _stockRows.Clear();
            _txnRows.Clear();
        }

        private async void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string filePath;
                if (StockStatusGrid.Visibility == Visibility.Visible && _stockRows.Any())
                {
                    var reportType = (cmbReportType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Report";
                    filePath = _excelService.ExportStockStatus(_stockRows, reportType);
                }
                else if (TransactionGrid.Visibility == Visibility.Visible && _txnRows.Any())
                {
                    var reportType = (cmbReportType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Transactions";
                    filePath = _excelService.ExportTransactions(_txnRows, reportType);
                }
                else
                {
                    MessageBox.Show("No data to export. Please generate a report first.",
                        "Nothing to Export", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var result = MessageBox.Show($"Report exported successfully!\n\nFile: {filePath}\n\nOpen file?",
                    "Export Successful", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (result == MessageBoxResult.Yes)
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            var printDlg = new PrintDialog();
            if (printDlg.ShowDialog() == true)
            {
                FlowDocument fd;
                string title = (cmbReportType.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Report";

                if (StockStatusGrid.Visibility == Visibility.Visible && _stockRows.Any())
                    fd = CreateStockPrintDocument(title, _stockRows);
                else if (TransactionGrid.Visibility == Visibility.Visible && _txnRows.Any())
                    fd = CreateTransactionPrintDocument(title, _txnRows);
                else
                    return;

                IDocumentPaginatorSource paginator = fd;
                printDlg.PrintDocument(paginator.DocumentPaginator, $"Embassy of India — {title}");
            }
        }

        private FlowDocument CreateStockPrintDocument(string title, List<StockStatusRow> rows)
        {
            var fd = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 10,
                PagePadding = new Thickness(40),
                ColumnWidth = double.PositiveInfinity
            };

            fd.Blocks.Add(new Paragraph(new Run("Embassy of India, Reykjavik"))
            { FontSize = 16, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center });
            fd.Blocks.Add(new Paragraph(new Run(title))
            { FontSize = 13, TextAlignment = TextAlignment.Center });
            fd.Blocks.Add(new Paragraph(new Run($"Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}"))
            { FontSize = 9, TextAlignment = TextAlignment.Center, Foreground = Brushes.Gray });

            var table = new Table { CellSpacing = 0 };
            foreach (var w in new[] { 35, 140, 90, 70, 60, 50, 80, 65, 100, 70 })
                table.Columns.Add(new TableColumn { Width = new GridLength(w) });

            var rg = new TableRowGroup();
            table.RowGroups.Add(rg);

            var hRow = new TableRow { Background = new SolidColorBrush(Color.FromRgb(26, 35, 126)) };
            foreach (var h in new[] { "#", "Item Name", "Register", "Barcode", "UOM", "Stock", "Min Stock", "Status", "Location", "Value" })
                hRow.Cells.Add(new TableCell(new Paragraph(new Run(h)
                { Foreground = Brushes.White, FontWeight = FontWeights.Bold })
                { Padding = new Thickness(4) }));
            rg.Rows.Add(hRow);

            int sno = 1;
            foreach (var r in rows)
            {
                var dRow = new TableRow();
                if (r.IsLowStock) dRow.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238));

                void AddCell(string text, bool bold = false, Brush? fg = null)
                {
                    var run = new Run(text);
                    if (bold) run.FontWeight = FontWeights.Bold;
                    var p = new Paragraph(run) { Padding = new Thickness(4) };
                    if (fg != null) run.Foreground = fg;
                    dRow.Cells.Add(new TableCell(p));
                }

                AddCell(sno++.ToString());
                AddCell(r.ItemName, true);
                AddCell($"{r.Category} {r.SubCategory}".Trim());
                AddCell(r.Barcode);
                AddCell(r.UOM);
                AddCell(r.CurrentStock.ToString(), true, r.IsLowStock ? Brushes.Red : Brushes.DarkGreen);
                AddCell(r.MinimumStock.ToString());
                AddCell(r.Status, true, r.IsLowStock ? Brushes.Red : Brushes.DarkGreen);
                AddCell(r.Location);
                AddCell(r.StockValue > 0 ? $"ISK {r.StockValue:N0}" : "-");

                rg.Rows.Add(dRow);
            }

            fd.Blocks.Add(table);
            return fd;
        }

        private FlowDocument CreateTransactionPrintDocument(string title, List<TransactionReportRow> rows)
        {
            var fd = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 10,
                PagePadding = new Thickness(40),
                ColumnWidth = double.PositiveInfinity
            };

            fd.Blocks.Add(new Paragraph(new Run("Embassy of India, Reykjavik"))
            { FontSize = 16, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center });
            fd.Blocks.Add(new Paragraph(new Run(title))
            { FontSize = 13, TextAlignment = TextAlignment.Center });
            fd.Blocks.Add(new Paragraph(new Run($"Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}"))
            { FontSize = 9, TextAlignment = TextAlignment.Center, Foreground = Brushes.Gray });

            var table = new Table { CellSpacing = 0 };
            foreach (var w in new[] { 50, 80, 50, 140, 90, 50, 80, 90, 100, 90, 100 })
                table.Columns.Add(new TableColumn { Width = new GridLength(w) });

            var rg = new TableRowGroup();
            table.RowGroups.Add(rg);

            var hRow = new TableRow { Background = new SolidColorBrush(Color.FromRgb(26, 35, 126)) };
            foreach (var h in new[] { "ID", "Date", "Type", "Item Name", "Category", "Qty", "Unit Price", "Total", "Location", "Person", "Invoice No." })
                hRow.Cells.Add(new TableCell(new Paragraph(new Run(h)
                { Foreground = Brushes.White, FontWeight = FontWeights.Bold })
                { Padding = new Thickness(4) }));
            rg.Rows.Add(hRow);

            foreach (var r in rows)
            {
                var dRow = new TableRow();
                var typeBrush = r.TransactionType == "IN" ? Brushes.DarkGreen :
                               r.TransactionType == "OUT" ? Brushes.DarkRed : Brushes.DarkOrange;

                void AddCell(string text, bool bold = false, Brush? fg = null)
                {
                    var run = new Run(text);
                    if (bold) run.FontWeight = FontWeights.Bold;
                    if (fg != null) run.Foreground = fg;
                    dRow.Cells.Add(new TableCell(new Paragraph(run) { Padding = new Thickness(4) }));
                }

                AddCell(r.TransactionID.ToString());
                AddCell(r.TransactionDate.ToString("dd-MMM-yy"));
                AddCell(r.TransactionType, true, typeBrush);
                AddCell(r.ItemName, true);
                AddCell(r.Category);
                AddCell(r.Quantity.ToString());
                AddCell($"{r.UnitPrice:N2}");
                AddCell($"ISK {r.TotalPrice:N2}", true);
                AddCell(r.Location);
                AddCell(r.Person);
                AddCell(r.InvoiceNo);

                rg.Rows.Add(dRow);
            }

            fd.Blocks.Add(table);

            decimal total = rows.Sum(r => r.TotalPrice);
            fd.Blocks.Add(new Paragraph(new Run($"Total Value: ISK {total:N2}"))
            { FontSize = 12, FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Right, Margin = new Thickness(0, 10, 0, 0) });

            return fd;
        }
    }
}
