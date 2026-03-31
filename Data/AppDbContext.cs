using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;

namespace EmbassyStockRegister.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }
        public DbSet<StockBalance> StockBalances { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EmbassyStockRegister", "StockRegister.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
            options.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryID = 1, CategoryName = "Consumable", SubCategory = "Kitchen", ColorCode = "#E65100", Icon = "🍽️" },
                new Category { CategoryID = 2, CategoryName = "Consumable", SubCategory = "Toilet", ColorCode = "#1565C0", Icon = "🚻" },
                new Category { CategoryID = 3, CategoryName = "Stationary", SubCategory = "", ColorCode = "#2E7D32", Icon = "✏️" },
                new Category { CategoryID = 4, CategoryName = "Fixed Assets", SubCategory = "Furniture & Fixture", ColorCode = "#6A1B9A", Icon = "🪑" },
                new Category { CategoryID = 5, CategoryName = "Digital Assets", SubCategory = "Computer & Peripherals", ColorCode = "#00838F", Icon = "💻" }
            );

            // Seed Admin User (password: admin123 - SHA256 hashed)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserID = 1,
                    Username = "admin",
                    PasswordHash = "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", // SHA256 of "admin123"
                    Role = "Admin",
                    FullName = "System Administrator",
                    IsActive = true,
                    LastLogin = new DateTime(2024, 1, 1)
                }
            );

            // Seed Locations
            modelBuilder.Entity<Location>().HasData(
                new Location { LocationID = 1, LocationName = "Reception", Floor = "Ground Floor", Block = "Main Building", Description = "Main Reception Area", IsActive = true },
                new Location { LocationID = 2, LocationName = "Ambassador's Office", Floor = "First Floor", Block = "Main Building", Description = "Ambassador's Office Suite", IsActive = true },
                new Location { LocationID = 3, LocationName = "Staff Office", Floor = "Ground Floor", Block = "Main Building", Description = "General Staff Office Area", IsActive = true },
                new Location { LocationID = 4, LocationName = "Conference Room", Floor = "First Floor", Block = "Main Building", Description = "Meeting and Conference Room", IsActive = true },
                new Location { LocationID = 5, LocationName = "Kitchen/Pantry", Floor = "Ground Floor", Block = "Main Building", Description = "Kitchen and Pantry Area", IsActive = true },
                new Location { LocationID = 6, LocationName = "Store Room", Floor = "Basement", Block = "Main Building", Description = "Main Storage Room", IsActive = true },
                new Location { LocationID = 7, LocationName = "IT Room", Floor = "Ground Floor", Block = "Main Building", Description = "IT and Server Room", IsActive = true }
            );

            // Seed Persons
            modelBuilder.Entity<Person>().HasData(
                new Person { PersonID = 1, FullName = "Ambassador", Designation = "Ambassador", Department = "Mission", ContactNo = "", Email = "", IsActive = true, JoiningDate = new DateTime(2023, 1, 1) },
                new Person { PersonID = 2, FullName = "First Secretary", Designation = "First Secretary", Department = "Admin", ContactNo = "", Email = "", IsActive = true, JoiningDate = new DateTime(2023, 1, 1) },
                new Person { PersonID = 3, FullName = "Store Incharge", Designation = "Store Keeper", Department = "Admin", ContactNo = "", Email = "", IsActive = true, JoiningDate = new DateTime(2023, 1, 1) }
            );

            // Seed Items - Kitchen
            modelBuilder.Entity<Item>().HasData(
                new Item { ItemID = 1, ItemName = "Tea Bags", CategoryID = 1, Barcode = "KB001", UnitOfMeasure = "Box", MinimumStock = 5, Description = "Black Tea Bags", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 2, ItemName = "Coffee (Instant)", CategoryID = 1, Barcode = "KB002", UnitOfMeasure = "Jar", MinimumStock = 3, Description = "Instant Coffee Jar", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 3, ItemName = "Sugar", CategoryID = 1, Barcode = "KB003", UnitOfMeasure = "Kg", MinimumStock = 2, Description = "White Sugar", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 4, ItemName = "Mineral Water Bottle", CategoryID = 1, Barcode = "KB004", UnitOfMeasure = "Case", MinimumStock = 10, Description = "Mineral Water 1.5L Bottles", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 5, ItemName = "Paper Cups", CategoryID = 1, Barcode = "KB005", UnitOfMeasure = "Pack", MinimumStock = 5, Description = "Disposable Paper Cups", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                // Toilet
                new Item { ItemID = 6, ItemName = "Hand Wash (Liquid)", CategoryID = 2, Barcode = "TB001", UnitOfMeasure = "Bottle", MinimumStock = 5, Description = "Liquid Hand Wash Soap", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 7, ItemName = "Toilet Paper Roll", CategoryID = 2, Barcode = "TB002", UnitOfMeasure = "Pack", MinimumStock = 10, Description = "Toilet Paper Rolls Pack", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 8, ItemName = "Air Freshener", CategoryID = 2, Barcode = "TB003", UnitOfMeasure = "Can", MinimumStock = 3, Description = "Aerosol Air Freshener", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 9, ItemName = "Hand Sanitizer", CategoryID = 2, Barcode = "TB004", UnitOfMeasure = "Bottle", MinimumStock = 5, Description = "Alcohol-based Hand Sanitizer", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                // Stationary
                new Item { ItemID = 10, ItemName = "A4 Paper (Ream)", CategoryID = 3, Barcode = "ST001", UnitOfMeasure = "Ream", MinimumStock = 10, Description = "A4 80gsm Printing Paper", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 11, ItemName = "Ball Point Pen", CategoryID = 3, Barcode = "ST002", UnitOfMeasure = "Box", MinimumStock = 5, Description = "Blue/Black Ball Point Pens Box of 50", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 12, ItemName = "Stapler", CategoryID = 3, Barcode = "ST003", UnitOfMeasure = "Pcs", MinimumStock = 2, Description = "Medium Size Stapler", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 13, ItemName = "Staple Pins (Box)", CategoryID = 3, Barcode = "ST004", UnitOfMeasure = "Box", MinimumStock = 5, Description = "Standard 26/6 Staple Pins Box", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 14, ItemName = "Sticky Notes", CategoryID = 3, Barcode = "ST005", UnitOfMeasure = "Pack", MinimumStock = 5, Description = "Post-it Sticky Notes 3x3 inch", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 15, ItemName = "File Folder", CategoryID = 3, Barcode = "ST006", UnitOfMeasure = "Pcs", MinimumStock = 20, Description = "A4 Manila File Folders", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                // Furniture
                new Item { ItemID = 16, ItemName = "Office Chair", CategoryID = 4, Barcode = "FF001", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "Ergonomic Office Chair with Armrests", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 17, ItemName = "Office Desk", CategoryID = 4, Barcode = "FF002", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "Standard Office Desk 120x60cm", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 18, ItemName = "Filing Cabinet", CategoryID = 4, Barcode = "FF003", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "4-Drawer Steel Filing Cabinet", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 19, ItemName = "Conference Table", CategoryID = 4, Barcode = "FF004", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "Large Conference Room Table", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                // Digital
                new Item { ItemID = 20, ItemName = "Desktop Computer", CategoryID = 5, Barcode = "DA001", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "Desktop PC with Monitor", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 21, ItemName = "Laptop", CategoryID = 5, Barcode = "DA002", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "Business Laptop i5/8GB/256GB", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 22, ItemName = "Printer (Laser)", CategoryID = 5, Barcode = "DA003", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "A4 Laser Printer", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 23, ItemName = "USB Mouse", CategoryID = 5, Barcode = "DA004", UnitOfMeasure = "Pcs", MinimumStock = 2, Description = "Optical USB Mouse", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 24, ItemName = "Keyboard", CategoryID = 5, Barcode = "DA005", UnitOfMeasure = "Pcs", MinimumStock = 2, Description = "USB Wired Keyboard", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) },
                new Item { ItemID = 25, ItemName = "Monitor (24 inch)", CategoryID = 5, Barcode = "DA006", UnitOfMeasure = "Pcs", MinimumStock = 1, Description = "24 inch Full HD Monitor", IsActive = true, CreatedDate = new DateTime(2024, 1, 1) }
            );

            // Seed Stock Balances
            modelBuilder.Entity<StockBalance>().HasData(
                new StockBalance { BalanceID = 1, ItemID = 1, LocationID = 5, CurrentQty = 15, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 2, ItemID = 2, LocationID = 5, CurrentQty = 8, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 3, ItemID = 3, LocationID = 5, CurrentQty = 3, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 4, ItemID = 4, LocationID = 5, CurrentQty = 20, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 5, ItemID = 5, LocationID = 5, CurrentQty = 4, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 6, ItemID = 6, LocationID = 6, CurrentQty = 2, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 7, ItemID = 7, LocationID = 6, CurrentQty = 12, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 8, ItemID = 8, LocationID = 6, CurrentQty = 5, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 9, ItemID = 9, LocationID = 6, CurrentQty = 7, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 10, ItemID = 10, LocationID = 6, CurrentQty = 3, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 11, ItemID = 11, LocationID = 6, CurrentQty = 8, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 12, ItemID = 12, LocationID = 3, CurrentQty = 4, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 13, ItemID = 13, LocationID = 6, CurrentQty = 6, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 14, ItemID = 14, LocationID = 3, CurrentQty = 10, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 15, ItemID = 15, LocationID = 6, CurrentQty = 25, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 16, ItemID = 16, LocationID = 3, CurrentQty = 10, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 17, ItemID = 17, LocationID = 3, CurrentQty = 8, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 18, ItemID = 18, LocationID = 3, CurrentQty = 5, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 19, ItemID = 19, LocationID = 4, CurrentQty = 2, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 20, ItemID = 20, LocationID = 3, CurrentQty = 5, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 21, ItemID = 21, LocationID = 3, CurrentQty = 4, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 22, ItemID = 22, LocationID = 3, CurrentQty = 2, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 23, ItemID = 23, LocationID = 3, CurrentQty = 6, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 24, ItemID = 24, LocationID = 3, CurrentQty = 5, LastUpdated = new DateTime(2024, 1, 1) },
                new StockBalance { BalanceID = 25, ItemID = 25, LocationID = 3, CurrentQty = 4, LastUpdated = new DateTime(2024, 1, 1) }
            );
        }
    }
}
