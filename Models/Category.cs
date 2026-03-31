using System.Collections.Generic;

namespace EmbassyStockRegister.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategory { get; set; } = string.Empty;
        public string ColorCode { get; set; } = "#1A237E";
        public string Icon { get; set; } = "📦";
        public List<Item> Items { get; set; } = new();
    }
}
