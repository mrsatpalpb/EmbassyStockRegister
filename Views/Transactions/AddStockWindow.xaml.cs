using EmbassyStockRegister.Data;
using EmbassyStockRegister.Helpers;
using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace EmbassyStockRegister.Views.Transactions
{
    public partial class AddStockWindow : Window
    {
        private readonly int _categoryId;
        private AppDbContext _db;

        public AddStockWindow(int categoryId)
        {
            InitializeComponent();
            _categoryId = categoryId;
            _db = new AppDbContext();

            dpTransactionDate.SelectedDate = DateTime.Today;

            Loaded += async (s, e) => await LoadDataAsync();

            // Wire up quantity/price change events for total calculation
            txtQuantity.TextChanged += (_, _) => CalculateTotal();
            txtUnitPrice.TextChanged += (_, _) => CalculateTotal();
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            // Load items for this category
            var items = await _db.Items
                .Where(i => i.IsActive && i.CategoryID == _categoryId)
                .OrderBy(i => i.ItemName)
                .ToListAsync();
            cmbItem.ItemsSource = items;

            // Load locations
            var locations = await _db.Locations
                .Where(l => l.IsActive)
                .OrderBy(l => l.LocationName)
                .ToListAsync();
            cmbLocation.ItemsSource = locations;
            if (locations.Count > 0)
                cmbLocation.SelectedIndex = 0;
        }

        private async void CmbItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbItem.SelectedItem is not Item item) return;

            txtBarcode.Text = item.Barcode;

            // Show current balance
            var balance = await _db.StockBalances
                .Where(b => b.ItemID == item.ItemID)
                .SumAsync(b => (decimal?)b.CurrentQty) ?? 0;

            txtCurrentItem.Text = $"{item.ItemName} ({item.UnitOfMeasure})";
            txtCurrentBalance.Text = $"Current Stock: {balance} {item.UnitOfMeasure}";
            CurrentStockPanel.Visibility = Visibility.Visible;
        }

        private void BtnSearchItem_Click(object sender, RoutedEventArgs e)
        {
            var searchText = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter item name or barcode to search:", "Search Item", "");
            if (string.IsNullOrWhiteSpace(searchText)) return;

            var items = _db.Items
                .Where(i => i.IsActive && i.CategoryID == _categoryId &&
                    (i.ItemName.ToLower().Contains(searchText.ToLower()) ||
                     i.Barcode.ToLower().Contains(searchText.ToLower())))
                .ToList();

            if (items.Count == 1)
            {
                cmbItem.SelectedItem = items[0];
            }
            else if (items.Count > 1)
            {
                cmbItem.ItemsSource = items;
                cmbItem.IsDropDownOpen = true;
            }
            else
            {
                MessageBox.Show("No items found.", "Search", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CalculateTotal()
        {
            if (decimal.TryParse(txtQuantity.Text, out decimal qty) &&
                decimal.TryParse(txtUnitPrice.Text, out decimal price))
            {
                txtTotalValue.Text = $"ISK {qty * price:N2}";
            }
        }

        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+$");
        }

        private void DecimalOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d*\.?\d*$");
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validation
            if (cmbItem.SelectedItem is not Item item)
            {
                MessageBox.Show("Please select an item.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtQuantity.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice);
            int? locationId = cmbLocation.SelectedValue as int?;

            try
            {
                // Save transaction
                var txn = new StockTransaction
                {
                    ItemID = item.ItemID,
                    TransactionType = "IN",
                    Quantity = qty,
                    UnitPrice = unitPrice,
                    LocationID = locationId,
                    TransactionDate = dpTransactionDate.SelectedDate ?? DateTime.Now,
                    InvoiceNo = txtInvoiceNo.Text.Trim(),
                    Remarks = txtRemarks.Text.Trim(),
                    CreatedBy = SessionHelper.CurrentUsername,
                    CreatedDate = DateTime.Now
                };
                _db.StockTransactions.Add(txn);

                // Update stock balance
                var balance = await _db.StockBalances
                    .FirstOrDefaultAsync(b => b.ItemID == item.ItemID && b.LocationID == locationId);

                if (balance == null)
                {
                    _db.StockBalances.Add(new StockBalance
                    {
                        ItemID = item.ItemID,
                        LocationID = locationId,
                        CurrentQty = qty,
                        LastUpdated = DateTime.Now
                    });
                }
                else
                {
                    balance.CurrentQty += qty;
                    balance.LastUpdated = DateTime.Now;
                }

                await _db.SaveChangesAsync();

                MessageBox.Show($"Stock IN recorded!\n\nItem: {item.ItemName}\nQuantity: {qty} {item.UnitOfMeasure}\nTotal Value: ISK {qty * unitPrice:N2}",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving stock: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _db?.Dispose();
            base.OnClosed(e);
        }
    }
}
