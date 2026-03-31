using EmbassyStockRegister.Data;
using EmbassyStockRegister.Helpers;
using EmbassyStockRegister.Models;
using EmbassyStockRegister.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace EmbassyStockRegister.ViewModels
{
    public class StockRegisterRow
    {
        public int ItemID { get; set; }
        public int SNo { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public decimal MinimumStock { get; set; }
        public decimal UnitPrice { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Person { get; set; } = string.Empty;
        public bool IsLowStock { get; set; }
        public string StatusText => IsLowStock ? "⚠️ Low" : "✅ OK";
        public string StatusColor => IsLowStock ? "#D32F2F" : "#138808";
        public string RowBackground => IsLowStock ? "#FFEBEE" : "Transparent";
    }

    public class StockRegisterViewModel : BaseViewModel
    {
        private int _categoryId;
        private string _categoryTitle = string.Empty;
        private string _searchText = string.Empty;
        private int _selectedLocationId = 0;
        private int _selectedPersonId = 0;
        private StockRegisterRow? _selectedRow;
        private bool _isLoading;
        private List<StockRegisterRow> _allRows = new();

        public int CategoryId { get => _categoryId; set => SetField(ref _categoryId, value); }
        public string CategoryTitle { get => _categoryTitle; set => SetField(ref _categoryTitle, value); }
        public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }
        public StockRegisterRow? SelectedRow { get => _selectedRow; set => SetField(ref _selectedRow, value); }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetField(ref _searchText, value);
                ApplyFilter();
            }
        }

        public int SelectedLocationId
        {
            get => _selectedLocationId;
            set
            {
                SetField(ref _selectedLocationId, value);
                ApplyFilter();
            }
        }

        public int SelectedPersonId
        {
            get => _selectedPersonId;
            set
            {
                SetField(ref _selectedPersonId, value);
                ApplyFilter();
            }
        }

        public ObservableCollection<StockRegisterRow> Rows { get; } = new();
        public ObservableCollection<Location> Locations { get; } = new();
        public ObservableCollection<Person> Persons { get; } = new();

        public int TotalItems => Rows.Count;
        public int LowStockCount => Rows.Count(r => r.IsLowStock);

        public ICommand RefreshCommand { get; }

        public StockRegisterViewModel()
        {
            RefreshCommand = new RelayCommand(async _ => await LoadAsync());
        }

        public async Task LoadAsync()
        {
            IsLoading = true;
            try
            {
                using var db = new AppDbContext();

                // Load filter data
                var locations = await db.Locations.Where(l => l.IsActive).OrderBy(l => l.LocationName).ToListAsync();
                Locations.Clear();
                Locations.Add(new Location { LocationID = 0, LocationName = "All Locations" });
                foreach (var l in locations) Locations.Add(l);

                var persons = await db.Persons.Where(p => p.IsActive).OrderBy(p => p.FullName).ToListAsync();
                Persons.Clear();
                Persons.Add(new Person { PersonID = 0, FullName = "All Persons" });
                foreach (var p in persons) Persons.Add(p);

                // Load items for this category
                var items = await db.Items
                    .Include(i => i.Category)
                    .Include(i => i.Balances).ThenInclude(b => b.Location)
                    .Where(i => i.IsActive && i.CategoryID == _categoryId)
                    .OrderBy(i => i.ItemName)
                    .ToListAsync();

                // Get last transaction info per item for person
                var lastTxns = await db.StockTransactions
                    .Include(t => t.Person)
                    .Where(t => items.Select(i => i.ItemID).Contains(t.ItemID))
                    .GroupBy(t => t.ItemID)
                    .Select(g => g.OrderByDescending(t => t.TransactionDate).First())
                    .ToListAsync();

                _allRows = new List<StockRegisterRow>();
                int sno = 1;
                foreach (var item in items)
                {
                    var currentQty = item.Balances.Sum(b => b.CurrentQty);
                    var primaryBalance = item.Balances.OrderByDescending(b => b.CurrentQty).FirstOrDefault();
                    var lastTxn = lastTxns.FirstOrDefault(t => t.ItemID == item.ItemID);

                    _allRows.Add(new StockRegisterRow
                    {
                        ItemID = item.ItemID,
                        SNo = sno++,
                        ItemName = item.ItemName,
                        Barcode = item.Barcode,
                        UOM = item.UnitOfMeasure,
                        CurrentStock = currentQty,
                        MinimumStock = item.MinimumStock,
                        UnitPrice = lastTxn?.UnitPrice ?? 0,
                        Location = primaryBalance?.Location?.LocationName ?? "Store Room",
                        Person = lastTxn?.Person?.FullName ?? "",
                        IsLowStock = currentQty <= item.MinimumStock
                    });
                }

                ApplyFilter();
            }
            finally
            {
                IsLoading = false;
                OnPropertyChanged(nameof(TotalItems));
                OnPropertyChanged(nameof(LowStockCount));
            }
        }

        private void ApplyFilter()
        {
            var filtered = _allRows.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var q = SearchText.ToLower();
                filtered = filtered.Where(r =>
                    r.ItemName.ToLower().Contains(q) ||
                    r.Barcode.ToLower().Contains(q));
            }

            Rows.Clear();
            int sno = 1;
            foreach (var row in filtered)
            {
                row.SNo = sno++;
                Rows.Add(row);
            }

            OnPropertyChanged(nameof(TotalItems));
            OnPropertyChanged(nameof(LowStockCount));
        }
    }
}
