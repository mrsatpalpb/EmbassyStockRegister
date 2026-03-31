using System;
using System.Collections.Generic;

namespace EmbassyStockRegister.Models
{
    public class Item
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string UnitOfMeasure { get; set; } = "Pcs";
        public decimal MinimumStock { get; set; } = 5;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Category? Category { get; set; }
        public List<StockTransaction> Transactions { get; set; } = new();
        public List<StockBalance> Balances { get; set; } = new();
    }
}
