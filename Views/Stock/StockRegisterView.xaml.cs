using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using EmbassyStockRegister.Services;
using EmbassyStockRegister.ViewModels;
using EmbassyStockRegister.Views.Transactions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Printing;

namespace EmbassyStockRegister.Views.Stock
{
    public partial class StockRegisterView : UserControl
    {
        private readonly StockRegisterViewModel _vm;
        private int _categoryId;
        private string _categoryTitle = string.Empty;

        public StockRegisterView()
        {
            InitializeComponent();
            _vm = new StockRegisterViewModel();
        }

        public void LoadCategory(int categoryId, string title)
        {
            _categoryId = categoryId;
            _categoryTitle = title;
            _vm.CategoryId = categoryId;
            _vm.CategoryTitle = title;

            // Set category header text (strip emoji for subtitle)
            txtCategoryTitle.Text = title.Replace("🍽️", "").Replace("🚻", "")
                .Replace("✏️", "").Replace("🪑", "").Replace("💻", "").Trim();

            Loaded += async (s, e) =>
            {
                await _vm.LoadAsync();
                BindData();
            };

            if (IsLoaded)
            {
                _ = _vm.LoadAsync().ContinueWith(_ => Dispatcher.Invoke(BindData));
            }
        }

        private void BindData()
        {
            StockGrid.ItemsSource = _vm.Rows;

            // Location ComboBox
            cmbLocation.ItemsSource = _vm.Locations;
            cmbLocation.SelectedIndex = 0;

            UpdateFooter();
        }

        private void UpdateFooter()
        {
            txtTotalItemsFooter.Text = $"Total: {_vm.TotalItems} Items";
            txtLowStockFooter.Text = _vm.LowStockCount > 0
                ? $"⚠️ {_vm.LowStockCount} Low Stock"
                : "✅ All Stock OK";
            txtHeaderTotalItems.Text = $"{_vm.TotalItems} Items";

            if (_vm.LowStockCount > 0)
            {
                txtHeaderLowStock.Text = $"{_vm.LowStockCount} Low Stock";
                LowStockBadgeHeader.Visibility = Visibility.Visible;
            }
            else
            {
                LowStockBadgeHeader.Visibility = Visibility.Collapsed;
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _vm.SearchText = txtSearch.Text;
            StockGrid.ItemsSource = null;
            StockGrid.ItemsSource = _vm.Rows;
            UpdateFooter();
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
        }

        private void CmbLocation_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbLocation.SelectedValue is int locId)
                _vm.SelectedLocationId = locId;
        }

        private void ChkShowAll_Changed(object sender, RoutedEventArgs e)
        {
            _ = _vm.LoadAsync().ContinueWith(_ => Dispatcher.Invoke(BindData));
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await _vm.LoadAsync();
            BindData();
        }

        private void StockGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = StockGrid.SelectedItem is StockRegisterRow;
            btnEditItem.IsEnabled = selected;
            btnDeleteItem.IsEnabled = selected;
        }

        private void StockGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (StockGrid.SelectedItem is StockRegisterRow row)
            {
                ShowItemDetails(row.ItemID);
            }
        }

        private void ShowItemDetails(int itemId)
        {
            // Can show a details popup here
        }

        private void BtnAddStock_Click(object sender, RoutedEventArgs e)
        {
            var win = new AddStockWindow(_categoryId);
            win.Owner = Window.GetWindow(this);
            if (win.ShowDialog() == true)
            {
                _ = _vm.LoadAsync().ContinueWith(_ => Dispatcher.Invoke(BindData));
            }
        }

        private void BtnIssueStock_Click(object sender, RoutedEventArgs e)
        {
            var selectedRow = StockGrid.SelectedItem as StockRegisterRow;
            var win = new IssueStockWindow(_categoryId, selectedRow?.ItemID);
            win.Owner = Window.GetWindow(this);
            if (win.ShowDialog() == true)
            {
                _ = _vm.LoadAsync().ContinueWith(_ => Dispatcher.Invoke(BindData));
            }
        }

        private async void BtnEditItem_Click(object sender, RoutedEventArgs e)
        {
            if (StockGrid.SelectedItem is not StockRegisterRow row) return;

            using var db = new AppDbContext();
            var item = await db.Items
                .Include(i => i.Category)
                .FirstOrDefaultAsync(i => i.ItemID == row.ItemID);

            if (item == null) return;

            var dlg = new Views.Masters.ItemEditDialog(item);
            dlg.Owner = Window.GetWindow(this);
            if (dlg.ShowDialog() == true)
            {
                await _vm.LoadAsync();
                BindData();
            }
        }

        private async void BtnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (StockGrid.SelectedItem is not StockRegisterRow row) return;

            var result = MessageBox.Show($"Deactivate item '{row.ItemName}'?\nThis will hide it from the register.",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var item = await db.Items.FindAsync(row.ItemID);
            if (item != null)
            {
                item.IsActive = false;
                await db.SaveChangesAsync();
                await _vm.LoadAsync();
                BindData();
                MessageBox.Show("Item deactivated.", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var exportService = new ExcelExportService();
                var items = _vm.Rows
                    .Select(r => new EmbassyStockRegister.Models.Item
                    {
                        ItemID = r.ItemID,
                        ItemName = r.ItemName,
                        Barcode = r.Barcode,
                        UnitOfMeasure = r.UOM,
                        MinimumStock = r.MinimumStock,
                        Balances = new System.Collections.Generic.List<StockBalance>
                        {
                            new StockBalance { CurrentQty = r.CurrentStock }
                        }
                    }).ToList();

                var reportService = new ReportService();
                var rows = await reportService.GetStockStatusAsync(_categoryId);
                var filePath = exportService.ExportStockStatus(rows, _categoryTitle);

                var result = MessageBox.Show($"Excel exported to:\n{filePath}\n\nOpen file?",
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
            PrintDialog printDlg = new PrintDialog();
            if (printDlg.ShowDialog() == true)
            {
                // Create a printable visual
                var fd = CreatePrintDocument();
                IDocumentPaginatorSource paginator = fd;
                printDlg.PrintDocument(paginator.DocumentPaginator, $"{_categoryTitle} - Stock Register");
            }
        }

        private FlowDocument CreatePrintDocument()
        {
            var fd = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 11,
                PagePadding = new Thickness(40),
                ColumnWidth = double.PositiveInfinity
            };

            // Title
            var title = new Paragraph(new Run("Embassy of India, Reykjavik"))
            {
                FontSize = 18, FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center
            };
            fd.Blocks.Add(title);

            var subtitle = new Paragraph(new Run($"{_categoryTitle} - Stock Register"))
            {
                FontSize = 14, TextAlignment = TextAlignment.Center
            };
            fd.Blocks.Add(subtitle);

            var dateP = new Paragraph(new Run($"Printed: {DateTime.Now:dd-MMM-yyyy HH:mm}"))
            {
                FontSize = 10, TextAlignment = TextAlignment.Center, Foreground = Brushes.Gray
            };
            fd.Blocks.Add(dateP);

            // Table
            var table = new Table { CellSpacing = 0 };
            table.Columns.Add(new TableColumn { Width = new GridLength(30) });
            table.Columns.Add(new TableColumn { Width = new GridLength(160) });
            table.Columns.Add(new TableColumn { Width = new GridLength(80) });
            table.Columns.Add(new TableColumn { Width = new GridLength(50) });
            table.Columns.Add(new TableColumn { Width = new GridLength(80) });
            table.Columns.Add(new TableColumn { Width = new GridLength(60) });
            table.Columns.Add(new TableColumn { Width = new GridLength(70) });

            var rowGroup = new TableRowGroup();
            table.RowGroups.Add(rowGroup);

            // Header row
            var hRow = new TableRow { Background = new SolidColorBrush(Color.FromRgb(26, 35, 126)) };
            string[] headers = { "#", "Item Name", "Barcode", "UOM", "Stock", "Min", "Status" };
            foreach (var h in headers)
            {
                hRow.Cells.Add(new TableCell(
                    new Paragraph(new Run(h) { Foreground = Brushes.White, FontWeight = FontWeights.Bold })
                    { Padding = new Thickness(4) }));
            }
            rowGroup.Rows.Add(hRow);

            // Data rows
            int sno = 1;
            foreach (var row in _vm.Rows)
            {
                var dRow = new TableRow();
                if (row.IsLowStock)
                    dRow.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238));

                dRow.Cells.Add(new TableCell(new Paragraph(new Run(sno++.ToString())) { Padding = new Thickness(4) }));
                dRow.Cells.Add(new TableCell(new Paragraph(new Run(row.ItemName)) { Padding = new Thickness(4) }));
                dRow.Cells.Add(new TableCell(new Paragraph(new Run(row.Barcode)) { Padding = new Thickness(4) }));
                dRow.Cells.Add(new TableCell(new Paragraph(new Run(row.UOM)) { Padding = new Thickness(4) }));
                dRow.Cells.Add(new TableCell(new Paragraph(new Run(row.CurrentStock.ToString())) { Padding = new Thickness(4) }));
                dRow.Cells.Add(new TableCell(new Paragraph(new Run(row.MinimumStock.ToString())) { Padding = new Thickness(4) }));
                dRow.Cells.Add(new TableCell(new Paragraph(new Run(row.StatusText)
                {
                    Foreground = row.IsLowStock ? Brushes.Red : Brushes.Green
                }) { Padding = new Thickness(4) }));

                rowGroup.Rows.Add(dRow);
            }

            fd.Blocks.Add(table);
            return fd;
        }
    }
}
