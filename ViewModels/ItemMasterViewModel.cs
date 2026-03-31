using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace EmbassyStockRegister.ViewModels
{
    public class ItemMasterViewModel : BaseViewModel
    {
        private Item? _selectedItem;
        private string _searchText = string.Empty;
        private bool _isEditing;

        private string _formItemName = string.Empty;
        private int _formCategoryId = 1;
        private string _formBarcode = string.Empty;
        private string _formUOM = "Pcs";
        private decimal _formMinStock = 5;
        private string _formDescription = string.Empty;
        private bool _formIsActive = true;

        public ObservableCollection<Item> Items { get; } = new();
        public ObservableCollection<Category> Categories { get; } = new();

        public Item? SelectedItem
        {
            get => _selectedItem;
            set
            {
                SetField(ref _selectedItem, value);
                if (value != null) LoadForm(value);
            }
        }

        public string SearchText
        {
            get => _searchText;
            set { SetField(ref _searchText, value); _ = LoadAsync(); }
        }

        public bool IsEditing { get => _isEditing; set => SetField(ref _isEditing, value); }
        public string FormItemName { get => _formItemName; set => SetField(ref _formItemName, value); }
        public int FormCategoryId { get => _formCategoryId; set => SetField(ref _formCategoryId, value); }
        public string FormBarcode { get => _formBarcode; set => SetField(ref _formBarcode, value); }
        public string FormUOM { get => _formUOM; set => SetField(ref _formUOM, value); }
        public decimal FormMinStock { get => _formMinStock; set => SetField(ref _formMinStock, value); }
        public string FormDescription { get => _formDescription; set => SetField(ref _formDescription, value); }
        public bool FormIsActive { get => _formIsActive; set => SetField(ref _formIsActive, value); }

        public ICommand AddNewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand GenerateBarcodeCommand { get; }

        public ItemMasterViewModel()
        {
            AddNewCommand = new RelayCommand(_ => StartNew());
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedItem != null);
            CancelCommand = new RelayCommand(_ => { IsEditing = false; ClearForm(); });
            GenerateBarcodeCommand = new RelayCommand(_ => GenerateBarcode());
        }

        public async Task LoadAsync()
        {
            using var db = new AppDbContext();

            var cats = await db.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            Categories.Clear();
            foreach (var c in cats) Categories.Add(c);

            var q = db.Items.Include(i => i.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var s = SearchText.ToLower();
                q = q.Where(i => i.ItemName.ToLower().Contains(s) ||
                                 i.Barcode.ToLower().Contains(s) ||
                                 i.Description.ToLower().Contains(s));
            }
            var items = await q.OrderBy(i => i.CategoryID).ThenBy(i => i.ItemName).ToListAsync();
            Items.Clear();
            foreach (var i in items) Items.Add(i);
        }

        private void StartNew()
        {
            SelectedItem = null;
            ClearForm();
            IsEditing = true;
        }

        private void ClearForm()
        {
            FormItemName = string.Empty;
            FormCategoryId = 1;
            FormBarcode = string.Empty;
            FormUOM = "Pcs";
            FormMinStock = 5;
            FormDescription = string.Empty;
            FormIsActive = true;
        }

        private void LoadForm(Item item)
        {
            FormItemName = item.ItemName;
            FormCategoryId = item.CategoryID;
            FormBarcode = item.Barcode;
            FormUOM = item.UnitOfMeasure;
            FormMinStock = item.MinimumStock;
            FormDescription = item.Description;
            FormIsActive = item.IsActive;
            IsEditing = true;
        }

        private void GenerateBarcode()
        {
            FormBarcode = $"BC{DateTime.Now:yyyyMMddHHmmss}";
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(FormItemName))
            {
                MessageBox.Show("Item Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            if (SelectedItem == null)
            {
                db.Items.Add(new Item
                {
                    ItemName = FormItemName,
                    CategoryID = FormCategoryId,
                    Barcode = FormBarcode,
                    UnitOfMeasure = FormUOM,
                    MinimumStock = FormMinStock,
                    Description = FormDescription,
                    IsActive = FormIsActive,
                    CreatedDate = DateTime.Now
                });
            }
            else
            {
                var existing = await db.Items.FindAsync(SelectedItem.ItemID);
                if (existing != null)
                {
                    existing.ItemName = FormItemName;
                    existing.CategoryID = FormCategoryId;
                    existing.Barcode = FormBarcode;
                    existing.UnitOfMeasure = FormUOM;
                    existing.MinimumStock = FormMinStock;
                    existing.Description = FormDescription;
                    existing.IsActive = FormIsActive;
                }
            }

            await db.SaveChangesAsync();
            IsEditing = false;
            ClearForm();
            await LoadAsync();
            MessageBox.Show("Item saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task DeleteAsync()
        {
            if (SelectedItem == null) return;
            var result = MessageBox.Show($"Deactivate item '{SelectedItem.ItemName}'?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var item = await db.Items.FindAsync(SelectedItem.ItemID);
            if (item != null)
            {
                item.IsActive = false;
                await db.SaveChangesAsync();
            }

            IsEditing = false;
            ClearForm();
            SelectedItem = null;
            await LoadAsync();
        }
    }
}
