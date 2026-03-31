using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace EmbassyStockRegister.Views.Masters
{
    public partial class ItemEditDialog : Window
    {
        private readonly Item _item;

        private class CategoryItem
        {
            public int CategoryID { get; set; }
            public string DisplayName { get; set; } = string.Empty;
        }

        public ItemEditDialog(Item item)
        {
            InitializeComponent();
            _item = item;
            Loaded += ItemEditDialog_Loaded;
        }

        private async void ItemEditDialog_Loaded(object sender, RoutedEventArgs e)
        {
            using var db = new AppDbContext();
            var categories = await db.Categories.ToListAsync();
            var catList = categories.Select(c => new CategoryItem
            {
                CategoryID = c.CategoryID,
                DisplayName = string.IsNullOrEmpty(c.SubCategory) ? c.CategoryName : $"{c.CategoryName} — {c.SubCategory}"
            }).ToList();

            cmbCategory.ItemsSource = catList;

            // Populate fields
            txtItemName.Text = _item.ItemName;
            txtName.Text = _item.ItemName;
            txtBarcode.Text = _item.Barcode;
            txtMinStock.Text = _item.MinimumStock.ToString();
            txtDescription.Text = _item.Description;
            chkIsActive.IsChecked = _item.IsActive;

            // Set UOM
            cmbUOM.Text = _item.UnitOfMeasure;

            // Set category
            cmbCategory.SelectedValue = _item.CategoryID;
        }

        private void BtnGenerateBarcode_Click(object sender, RoutedEventArgs e)
        {
            var prefix = "BC";
            if (cmbCategory.SelectedValue is int catId)
            {
                prefix = catId switch { 1 => "KB", 2 => "TB", 3 => "ST", 4 => "FF", 5 => "DA", _ => "BC" };
            }
            txtBarcode.Text = $"{prefix}{DateTime.Now:yyMMddHHmmss}";
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Item Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            if (cmbCategory.SelectedValue is not int selectedCatId)
            {
                MessageBox.Show("Please select a register/category.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtMinStock.Text, out decimal minStock))
                minStock = 5;

            try
            {
                using var db = new AppDbContext();
                var dbItem = await db.Items.FindAsync(_item.ItemID);
                if (dbItem == null) return;

                dbItem.ItemName = txtName.Text.Trim();
                dbItem.CategoryID = selectedCatId;
                dbItem.Barcode = txtBarcode.Text.Trim();
                dbItem.UnitOfMeasure = cmbUOM.Text.Trim();
                dbItem.MinimumStock = minStock;
                dbItem.Description = txtDescription.Text.Trim();
                dbItem.IsActive = chkIsActive.IsChecked == true;

                await db.SaveChangesAsync();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
        }
    }
}
