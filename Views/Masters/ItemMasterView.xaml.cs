using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using EmbassyStockRegister.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EmbassyStockRegister.Views.Masters
{
    public class CategoryDisplayItem
    {
        public int CategoryID { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }

    public partial class ItemMasterView : UserControl
    {
        private readonly ItemMasterViewModel _vm;
        private int? _editingId;
        private List<Item> _allItems = new();

        public ItemMasterView()
        {
            InitializeComponent();
            _vm = new ItemMasterViewModel();
            chkIsActive.IsChecked = true;

            Loaded += async (s, e) =>
            {
                await LoadCategoriesAsync();
                await LoadItemsAsync();
            };
        }

        private async System.Threading.Tasks.Task LoadCategoriesAsync()
        {
            using var db = new AppDbContext();
            var cats = await db.Categories.OrderBy(c => c.CategoryName).ToListAsync();

            var displayCats = new List<CategoryDisplayItem>
            {
                new CategoryDisplayItem { CategoryID = 0, DisplayName = "All Categories" }
            };
            displayCats.AddRange(cats.Select(c => new CategoryDisplayItem
            {
                CategoryID = c.CategoryID,
                DisplayName = string.IsNullOrEmpty(c.SubCategory)
                    ? c.CategoryName
                    : $"{c.CategoryName} - {c.SubCategory}"
            }));

            cmbCategoryFilter.ItemsSource = displayCats;
            cmbCategoryFilter.SelectedIndex = 0;

            cmbCategory.ItemsSource = displayCats.Skip(1).ToList();
            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }

        private async System.Threading.Tasks.Task LoadItemsAsync()
        {
            using var db = new AppDbContext();
            var q = db.Items.Include(i => i.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var s = txtSearch.Text.ToLower();
                q = q.Where(i => i.ItemName.ToLower().Contains(s) ||
                                 i.Barcode.ToLower().Contains(s));
            }

            if (cmbCategoryFilter.SelectedValue is int catId && catId > 0)
                q = q.Where(i => i.CategoryID == catId);

            _allItems = await q.OrderBy(i => i.CategoryID).ThenBy(i => i.ItemName).ToListAsync();
            ItemGrid.ItemsSource = _allItems;
            txtItemCount.Text = $"{_allItems.Count} item(s)";
        }

        private async void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            await LoadItemsAsync();
        }

        private async void CmbCategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadItemsAsync();
        }

        private void ItemGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ItemGrid.SelectedItem is not Item item) return;
            _editingId = item.ItemID;

            txtItemName.Text = item.ItemName;

            // Set category
            var catItems = cmbCategory.ItemsSource as List<CategoryDisplayItem>;
            var catItem = catItems?.FirstOrDefault(c => c.CategoryID == item.CategoryID);
            if (catItem != null) cmbCategory.SelectedItem = catItem;

            txtBarcode.Text = item.Barcode;

            // Set UOM
            foreach (ComboBoxItem uomItem in cmbUOM.Items)
            {
                if (uomItem.Content?.ToString() == item.UnitOfMeasure)
                {
                    cmbUOM.SelectedItem = uomItem;
                    break;
                }
            }

            txtMinStock.Text = item.MinimumStock.ToString();
            txtDescription.Text = item.Description;
            chkIsActive.IsChecked = item.IsActive;
        }

        private void BtnAddNew_Click(object sender, RoutedEventArgs e)
        {
            _editingId = null;
            ItemGrid.SelectedItem = null;
            ClearForm();
        }

        private void BtnGenerateBarcode_Click(object sender, RoutedEventArgs e)
        {
            txtBarcode.Text = $"BC{DateTime.Now:yyyyMMddHHmmss}";
        }

        private void ClearForm()
        {
            txtItemName.Text = string.Empty;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            txtBarcode.Text = string.Empty;
            if (cmbUOM.Items.Count > 0) cmbUOM.SelectedIndex = 0;
            txtMinStock.Text = "5";
            txtDescription.Text = string.Empty;
            chkIsActive.IsChecked = true;
            txtItemName.Focus();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Item Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbCategory.SelectedValue is not int catId || catId == 0)
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal.TryParse(txtMinStock.Text, out decimal minStock);
            string uom = (cmbUOM.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Pcs";

            using var db = new AppDbContext();

            if (_editingId == null)
            {
                db.Items.Add(new Item
                {
                    ItemName = txtItemName.Text.Trim(),
                    CategoryID = catId,
                    Barcode = txtBarcode.Text.Trim(),
                    UnitOfMeasure = uom,
                    MinimumStock = minStock,
                    Description = txtDescription.Text.Trim(),
                    IsActive = chkIsActive.IsChecked == true,
                    CreatedDate = DateTime.Now
                });
            }
            else
            {
                var existing = await db.Items.FindAsync(_editingId);
                if (existing != null)
                {
                    existing.ItemName = txtItemName.Text.Trim();
                    existing.CategoryID = catId;
                    existing.Barcode = txtBarcode.Text.Trim();
                    existing.UnitOfMeasure = uom;
                    existing.MinimumStock = minStock;
                    existing.Description = txtDescription.Text.Trim();
                    existing.IsActive = chkIsActive.IsChecked == true;
                }
            }

            await db.SaveChangesAsync();
            await LoadItemsAsync();
            ClearForm();
            _editingId = null;
            MessageBox.Show("Item saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            _editingId = null;
            ItemGrid.SelectedItem = null;
            ClearForm();
        }
    }
}
