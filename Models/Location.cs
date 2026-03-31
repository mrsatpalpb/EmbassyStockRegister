namespace EmbassyStockRegister.Models
{
    public class Location
    {
        public int LocationID { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string Floor { get; set; } = string.Empty;
        public string Block { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
