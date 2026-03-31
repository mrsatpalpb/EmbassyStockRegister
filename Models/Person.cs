using System;

namespace EmbassyStockRegister.Models
{
    public class Person
    {
        public int PersonID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime JoiningDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}
