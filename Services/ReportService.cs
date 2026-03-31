using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmbassyStockRegister.Services
{
    public class StockStatusRow
    {
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string UOM { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public decimal MinimumStock { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsLowStock { get; set; }
        public decimal StockValue { get; set; }
    }

    public class TransactionReportRow
    {
        public int TransactionID { get; set; }
        public DateTime TransactionDate { get; set; }
        public string TransactionType { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Person { get; set; } = string.Empty;
        public string InvoiceNo { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class ReportService
    {
        public async Task<List<StockStatusRow>> GetStockStatusAsync(int? categoryId = null)
        {
            using var db = new AppDbContext();
            var query = db.StockBalances
                .Include(b => b.Item).ThenInclude(i => i!.Category)
                .Include(b => b.Location)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(b => b.Item != null && b.Item.CategoryID == categoryId.Value);

            var balances = await query.ToListAsync();

            var result = balances
                .Where(b => b.Item != null)
                .Select(b => new StockStatusRow
                {
                    ItemName = b.Item!.ItemName,
                    Category = b.Item.Category?.CategoryName ?? "",
                    SubCategory = b.Item.Category?.SubCategory ?? "",
                    Barcode = b.Item.Barcode,
                    UOM = b.Item.UnitOfMeasure,
                    CurrentStock = b.CurrentQty,
                    MinimumStock = b.Item.MinimumStock,
                    Location = b.Location?.LocationName ?? "General",
                    IsLowStock = b.CurrentQty <= b.Item.MinimumStock,
                    Status = b.CurrentQty <= b.Item.MinimumStock ? "Low Stock" : "OK",
                    StockValue = 0
                })
                .OrderBy(r => r.Category)
                .ThenBy(r => r.ItemName)
                .ToList();

            return result;
        }

        public async Task<List<StockStatusRow>> GetShortageReportAsync()
        {
            var all = await GetStockStatusAsync();
            return all.Where(r => r.IsLowStock).ToList();
        }

        public async Task<List<TransactionReportRow>> GetTransactionHistoryAsync(
            DateTime? fromDate = null, DateTime? toDate = null, int? categoryId = null)
        {
            using var db = new AppDbContext();
            var query = db.StockTransactions
                .Include(t => t.Item).ThenInclude(i => i!.Category)
                .Include(t => t.Location)
                .Include(t => t.Person)
                .AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(t => t.TransactionDate >= fromDate.Value);
            if (toDate.HasValue)
                query = query.Where(t => t.TransactionDate <= toDate.Value.AddDays(1));
            if (categoryId.HasValue)
                query = query.Where(t => t.Item != null && t.Item.CategoryID == categoryId.Value);

            var txns = await query.OrderByDescending(t => t.TransactionDate).ToListAsync();

            return txns.Select(t => new TransactionReportRow
            {
                TransactionID = t.TransactionID,
                TransactionDate = t.TransactionDate,
                TransactionType = t.TransactionType,
                ItemName = t.Item?.ItemName ?? "",
                Category = t.Item?.Category?.CategoryName ?? "",
                Quantity = t.Quantity,
                UnitPrice = t.UnitPrice,
                TotalPrice = t.Quantity * t.UnitPrice,
                Location = t.Location?.LocationName ?? "",
                Person = t.Person?.FullName ?? "",
                InvoiceNo = t.InvoiceNo,
                Remarks = t.Remarks,
                CreatedBy = t.CreatedBy
            }).ToList();
        }

        public async Task<List<TransactionReportRow>> GetPersonWiseReportAsync(int personId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using var db = new AppDbContext();
            var query = db.StockTransactions
                .Include(t => t.Item).ThenInclude(i => i!.Category)
                .Include(t => t.Location)
                .Include(t => t.Person)
                .Where(t => t.PersonID == personId);

            if (fromDate.HasValue) query = query.Where(t => t.TransactionDate >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(t => t.TransactionDate <= toDate.Value.AddDays(1));

            var txns = await query.OrderByDescending(t => t.TransactionDate).ToListAsync();

            return txns.Select(t => new TransactionReportRow
            {
                TransactionID = t.TransactionID,
                TransactionDate = t.TransactionDate,
                TransactionType = t.TransactionType,
                ItemName = t.Item?.ItemName ?? "",
                Category = t.Item?.Category?.CategoryName ?? "",
                Quantity = t.Quantity,
                UnitPrice = t.UnitPrice,
                TotalPrice = t.Quantity * t.UnitPrice,
                Location = t.Location?.LocationName ?? "",
                Person = t.Person?.FullName ?? "",
                InvoiceNo = t.InvoiceNo,
                Remarks = t.Remarks,
                CreatedBy = t.CreatedBy
            }).ToList();
        }

        public async Task<List<TransactionReportRow>> GetLocationWiseReportAsync(int locationId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using var db = new AppDbContext();
            var query = db.StockTransactions
                .Include(t => t.Item).ThenInclude(i => i!.Category)
                .Include(t => t.Location)
                .Include(t => t.Person)
                .Where(t => t.LocationID == locationId);

            if (fromDate.HasValue) query = query.Where(t => t.TransactionDate >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(t => t.TransactionDate <= toDate.Value.AddDays(1));

            var txns = await query.OrderByDescending(t => t.TransactionDate).ToListAsync();

            return txns.Select(t => new TransactionReportRow
            {
                TransactionID = t.TransactionID,
                TransactionDate = t.TransactionDate,
                TransactionType = t.TransactionType,
                ItemName = t.Item?.ItemName ?? "",
                Category = t.Item?.Category?.CategoryName ?? "",
                Quantity = t.Quantity,
                UnitPrice = t.UnitPrice,
                TotalPrice = t.Quantity * t.UnitPrice,
                Location = t.Location?.LocationName ?? "",
                Person = t.Person?.FullName ?? "",
                InvoiceNo = t.InvoiceNo,
                Remarks = t.Remarks,
                CreatedBy = t.CreatedBy
            }).ToList();
        }

        public async Task<Dictionary<string, decimal>> GetCategorySummaryAsync()
        {
            using var db = new AppDbContext();
            var balances = await db.StockBalances
                .Include(b => b.Item).ThenInclude(i => i!.Category)
                .ToListAsync();

            return balances
                .Where(b => b.Item?.Category != null)
                .GroupBy(b => b.Item!.Category!.CategoryName + (string.IsNullOrEmpty(b.Item.Category.SubCategory) ? "" : $" - {b.Item.Category.SubCategory}"))
                .ToDictionary(g => g.Key, g => g.Sum(b => b.CurrentQty));
        }
    }
}
