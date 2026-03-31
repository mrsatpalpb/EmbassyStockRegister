using System;

namespace EmbassyStockRegister.Models
{
    public class StockBalance
    {
        public int BalanceID { get; set; }
        public int ItemID { get; set; }
        public int? LocationID { get; set; }
        public decimal CurrentQty { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;
        public Item? Item { get; set; }
        public Location? Location { get; set; }
    }
}
