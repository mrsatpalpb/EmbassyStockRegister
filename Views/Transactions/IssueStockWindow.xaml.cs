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
using System.Windows.Media;

namespace EmbassyStockRegister.Views.Transactions
{
    public partial class IssueStockWindow : Window
    {
        private readonly int _categoryId;
        private readonly int? _preSelectedItemId;
        private readonly AppDbContext _db;
        private decimal _currentStock = 0;

        public IssueStockWindow(int categoryId, int? preSelectedItemId = null)
        {
            InitializeComponent();
            _categoryId = categoryId;
            _preSelectedItemId = preSelectedItemId;
            _db = new AppDbContext();

            dpTransactionDate.SelectedDate = DateTime.Today;
            Loaded += async (s, e) => await LoadDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            // Load items for this category
            var items = await _db.Items
                .Where(i => i.IsActive && i.CategoryID == _categoryId)
                .OrderBy(i => i.ItemName)
                .ToListAsync();
            cmbItem.ItemsSource = items;

            // Pre-select if given
            if (_preSelectedItemId.HasValue)
            {
                var item = items.FirstOrDefault(i => i.ItemID == _preSelectedItemId.Value);
                if (item != null) cmbItem.SelectedItem = item;
            }

            // Load persons
            var persons = await _db.Persons
                .Where(p => p.IsActive)
                .OrderBy(p => p.FullName)
                .ToListAsync();
            cmbPerson.ItemsSource = persons;
            if (persons.Count > 0) cmbPerson.SelectedIndex = 0;

            // Load locations
            var locations = await _db.Locations
                .Where(l => l.IsActive)
                .OrderBy(l => l.LocationName)
                .ToListAsync();
            cmbLocation.ItemsSource = locations;
            if (locations.Count > 0) cmbLocation.SelectedIndex = 0;
        }

        private async void CmbItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbItem.SelectedItem is not Item item) return;

            txtUOMLabel.Text = item.UnitOfMeasure;

            // Get current stock
            _currentStock = await _db.StockBalances
                .Where(b => b.ItemID == item.ItemID)
                .SumAsync(b => (decimal?)b.CurrentQty) ?? 0;

            txtItemInfo.Text = item.ItemName;
            txtLocationInfo.Text = $"Min. Stock: {item.MinimumStock} {item.UnitOfMeasure}";
            txtCurrentQty.Text = $"{_currentStock} {item.UnitOfMeasure}";

            // Color badge based on stock level
            if (_currentStock <= item.MinimumStock)
            {
                StockQtyBadge.Background = new SolidColorBrush(Color.FromRgb(255, 205, 210));
                txtCurrentQty.Foreground = new SolidColorBrush(Color.FromRgb(198, 40, 40));
            }
            else
            {
                StockQtyBadge.Background = new SolidColorBrush(Color.FromRgb(200, 230, 201));
                txtCurrentQty.Foreground = new SolidColorBrush(Color.FromRgb(27, 94, 32));
            }

            StockInfoCard.Visibility = Visibility.Visible;
            ValidateQuantity();
        }

        private void TxtQuantity_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateQuantity();
        }

        private void ValidateQuantity()
        {
            if (!decimal.TryParse(txtQuantity.Text, out decimal qty)) return;

            if (qty > _currentStock)
            {
                txtWarning.Text = $"⚠️ Quantity ({qty}) exceeds current stock ({_currentStock}). This will result in a negative balance.";
                WarningPanel.Visibility = Visibility.Visible;
            }
            else
            {
                WarningPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^\d+\.?\d*$");
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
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

            if (qty > _currentStock)
            {
                var confirm = MessageBox.Show(
                    $"Stock quantity ({qty}) exceeds available stock ({_currentStock}).\nDo you still want to proceed?",
                    "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (confirm != MessageBoxResult.Yes) return;
            }

            int? personId = cmbPerson.SelectedValue as int?;
            int? locationId = cmbLocation.SelectedValue as int?;

            try
            {
                // Save OUT transaction
                var txn = new StockTransaction
                {
                    ItemID = item.ItemID,
                    TransactionType = "OUT",
                    Quantity = qty,
                    UnitPrice = 0,
                    PersonID = personId,
                    LocationID = locationId,
                    TransactionDate = dpTransactionDate.SelectedDate ?? DateTime.Now,
                    Remarks = txtRemarks.Text.Trim(),
                    CreatedBy = SessionHelper.CurrentUsername,
                    CreatedDate = DateTime.Now
                };
                _db.StockTransactions.Add(txn);

                // Update balance (reduce from primary location)
                var balance = await _db.StockBalances
                    .Where(b => b.ItemID == item.ItemID)
                    .OrderByDescending(b => b.CurrentQty)
                    .FirstOrDefaultAsync();

                if (balance != null)
                {
                    balance.CurrentQty = Math.Max(0, balance.CurrentQty - qty);
                    balance.LastUpdated = DateTime.Now;
                }

                await _db.SaveChangesAsync();

                var person = cmbPerson.SelectedItem is Person p ? p.FullName : "Unknown";
                MessageBox.Show($"Stock OUT recorded!\n\nItem: {item.ItemName}\nQty Issued: {qty} {item.UnitOfMeasure}\nIssued to: {person}",
                    "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
