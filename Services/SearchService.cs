using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmbassyStockRegister.Services
{
    public class SearchResult
    {
        public string Type { get; set; } = string.Empty; // Item, Person, Location
        public string Title { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public string Badge { get; set; } = string.Empty;
        public string BadgeColor { get; set; } = "#1A237E";
        public object? Data { get; set; }
    }

    public class SearchService
    {
        public async Task<List<SearchResult>> SearchAsync(string query, int? categoryId = null)
        {
            var results = new List<SearchResult>();
            if (string.IsNullOrWhiteSpace(query)) return results;

            query = query.ToLower().Trim();

            using var db = new AppDbContext();

            // Search Items
            var itemsQuery = db.Items
                .Include(i => i.Category)
                .Include(i => i.Balances)
                .Where(i => i.IsActive &&
                    (i.ItemName.ToLower().Contains(query) ||
                     i.Barcode.ToLower().Contains(query) ||
                     i.Description.ToLower().Contains(query)));

            if (categoryId.HasValue)
                itemsQuery = itemsQuery.Where(i => i.CategoryID == categoryId.Value);

            var items = await itemsQuery.ToListAsync();
            foreach (var item in items)
            {
                var currentQty = item.Balances.Sum(b => b.CurrentQty);
                var isLow = currentQty <= item.MinimumStock;
                results.Add(new SearchResult
                {
                    Type = "Item",
                    Title = item.ItemName,
                    SubTitle = $"Barcode: {item.Barcode} | UOM: {item.UnitOfMeasure} | Stock: {currentQty}",
                    Badge = item.Category?.CategoryName ?? "",
                    BadgeColor = item.Category?.ColorCode ?? "#1A237E",
                    Data = item
                });
            }

            // Search Persons (only if no category filter)
            if (!categoryId.HasValue)
            {
                var persons = await db.Persons
                    .Where(p => p.IsActive &&
                        (p.FullName.ToLower().Contains(query) ||
                         p.Designation.ToLower().Contains(query) ||
                         p.Department.ToLower().Contains(query) ||
                         p.Email.ToLower().Contains(query)))
                    .ToListAsync();

                foreach (var person in persons)
                {
                    results.Add(new SearchResult
                    {
                        Type = "Person",
                        Title = person.FullName,
                        SubTitle = $"{person.Designation} | {person.Department}",
                        Badge = "Person",
                        BadgeColor = "#138808",
                        Data = person
                    });
                }

                // Search Locations
                var locations = await db.Locations
                    .Where(l => l.IsActive &&
                        (l.LocationName.ToLower().Contains(query) ||
                         l.Floor.ToLower().Contains(query) ||
                         l.Block.ToLower().Contains(query) ||
                         l.Description.ToLower().Contains(query)))
                    .ToListAsync();

                foreach (var loc in locations)
                {
                    results.Add(new SearchResult
                    {
                        Type = "Location",
                        Title = loc.LocationName,
                        SubTitle = $"{loc.Floor} | {loc.Block}",
                        Badge = "Location",
                        BadgeColor = "#FF9933",
                        Data = loc
                    });
                }
            }

            return results;
        }

        public async Task<List<Item>> SearchItemsAsync(string query, int? categoryId = null)
        {
            using var db = new AppDbContext();
            var q = db.Items
                .Include(i => i.Category)
                .Include(i => i.Balances)
                .Where(i => i.IsActive);

            if (!string.IsNullOrWhiteSpace(query))
            {
                var lower = query.ToLower();
                q = q.Where(i => i.ItemName.ToLower().Contains(lower) ||
                                 i.Barcode.ToLower().Contains(lower));
            }

            if (categoryId.HasValue)
                q = q.Where(i => i.CategoryID == categoryId.Value);

            return await q.OrderBy(i => i.ItemName).ToListAsync();
        }
    }
}
