using System;

namespace EmbassyStockRegister.Models
{
    public class StockTransaction
    {
        public int TransactionID { get; set; }
        public int ItemID { get; set; }
        public string TransactionType { get; set; } = "IN"; // IN / OUT / ADJUST
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public int? LocationID { get; set; }
        public int? PersonID { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;
        public string InvoiceNo { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Item? Item { get; set; }
        public Location? Location { get; set; }
        public Person? Person { get; set; }
    }
}
