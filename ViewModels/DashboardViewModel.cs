using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace EmbassyStockRegister.ViewModels
{
    public class CategorySummaryItem
    {
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Icon { get; set; } = "📦";
        public string ColorCode { get; set; } = "#1A237E";
        public int TotalItems { get; set; }
        public int LowStockItems { get; set; }
        public decimal TotalQty { get; set; }
        public int CategoryID { get; set; }
        public string DisplayName => string.IsNullOrEmpty(SubCategory) ? CategoryName : $"{CategoryName} - {SubCategory}";
        public string StatusText => LowStockItems > 0 ? $"⚠️ {LowStockItems} Low Stock" : "✅ All OK";
        public string StatusColor => LowStockItems > 0 ? "#D32F2F" : "#138808";
    }

    public class LowStockAlert
    {
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal CurrentQty { get; set; }
        public decimal MinimumQty { get; set; }
        public string UOM { get; set; } = string.Empty;
        public string StatusText => $"{CurrentQty} {UOM} (Min: {MinimumQty})";
    }

    public class RecentTransactionItem
    {
        public string ItemName { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string UOM { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string Person { get; set; } = string.Empty;
        public string TypeColor => TransactionType == "IN" ? "#138808" : (TransactionType == "OUT" ? "#D32F2F" : "#FF9933");
        public string DateText => TransactionDate.ToString("dd MMM HH:mm");
    }

    public class DashboardViewModel : BaseViewModel
    {
        private int _totalItems;
        private int _lowStockCount;
        private int _todayTransactions;
        private decimal _totalStockValue;
        private bool _isLoading;

        public int TotalItems { get => _totalItems; set => SetField(ref _totalItems, value); }
        public int LowStockCount { get => _lowStockCount; set => SetField(ref _lowStockCount, value); }
        public int TodayTransactions { get => _todayTransactions; set => SetField(ref _todayTransactions, value); }
        public decimal TotalStockValue { get => _totalStockValue; set => SetField(ref _totalStockValue, value); }
        public bool IsLoading { get => _isLoading; set => SetField(ref _isLoading, value); }

        public ObservableCollection<CategorySummaryItem> CategorySummaries { get; } = new();
        public ObservableCollection<LowStockAlert> LowStockAlerts { get; } = new();
        public ObservableCollection<RecentTransactionItem> RecentTransactions { get; } = new();

        public async Task LoadAsync()
        {
            IsLoading = true;
            try
            {
                using var db = new AppDbContext();

                // Total active items
                TotalItems = await db.Items.CountAsync(i => i.IsActive);

                // Today's transactions
                var today = DateTime.Today;
                TodayTransactions = await db.StockTransactions
                    .CountAsync(t => t.TransactionDate >= today);

                // Category summaries
                var categories = await db.Categories
                    .Include(c => c.Items).ThenInclude(i => i.Balances)
                    .ToListAsync();

                CategorySummaries.Clear();
                int totalLow = 0;

                foreach (var cat in categories)
                {
                    var activeItems = cat.Items.Where(i => i.IsActive).ToList();
                    var lowItems = activeItems.Count(i =>
                        i.Balances.Sum(b => b.CurrentQty) <= i.MinimumStock);
                    totalLow += lowItems;

                    CategorySummaries.Add(new CategorySummaryItem
                    {
                        CategoryID = cat.CategoryID,
                        CategoryName = cat.CategoryName,
                        SubCategory = cat.SubCategory,
                        Icon = cat.Icon,
                        ColorCode = cat.ColorCode,
                        TotalItems = activeItems.Count,
                        LowStockItems = lowItems,
                        TotalQty = activeItems.SelectMany(i => i.Balances).Sum(b => b.CurrentQty)
                    });
                }

                LowStockCount = totalLow;

                // Low stock alerts
                var allBalances = await db.StockBalances
                    .Include(b => b.Item).ThenInclude(i => i!.Category)
                    .Where(b => b.Item != null && b.Item.IsActive)
                    .ToListAsync();

                LowStockAlerts.Clear();
                foreach (var b in allBalances.Where(b => b.CurrentQty <= b.Item!.MinimumStock)
                    .OrderBy(b => b.CurrentQty))
                {
                    LowStockAlerts.Add(new LowStockAlert
                    {
                        ItemName = b.Item!.ItemName,
                        Category = $"{b.Item.Category?.CategoryName ?? ""} {b.Item.Category?.SubCategory ?? ""}".Trim(),
                        CurrentQty = b.CurrentQty,
                        MinimumQty = b.Item.MinimumStock,
                        UOM = b.Item.UnitOfMeasure
                    });
                }

                // Recent transactions
                var recentTxns = await db.StockTransactions
                    .Include(t => t.Item)
                    .Include(t => t.Person)
                    .OrderByDescending(t => t.TransactionDate)
                    .Take(10)
                    .ToListAsync();

                RecentTransactions.Clear();
                foreach (var t in recentTxns)
                {
                    RecentTransactions.Add(new RecentTransactionItem
                    {
                        ItemName = t.Item?.ItemName ?? "Unknown",
                        TransactionType = t.TransactionType,
                        Quantity = t.Quantity,
                        UOM = t.Item?.UnitOfMeasure ?? "",
                        TransactionDate = t.TransactionDate,
                        Person = t.Person?.FullName ?? ""
                    });
                }
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
