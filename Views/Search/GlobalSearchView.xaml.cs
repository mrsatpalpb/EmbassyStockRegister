using EmbassyStockRegister.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace EmbassyStockRegister.Views.Search
{
    // View model for search result items with parsed color
    public class SearchResultDisplay
    {
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string SubTitle { get; set; } = string.Empty;
        public string Badge { get; set; } = string.Empty;
        public string BadgeColor { get; set; } = "#1A237E";
        public Color BadgeColorValue
        {
            get
            {
                try { return (Color)ColorConverter.ConvertFromString(BadgeColor); }
                catch { return Color.FromRgb(26, 35, 126); }
            }
        }
        public object? Data { get; set; }
    }

    public partial class GlobalSearchView : UserControl
    {
        private readonly SearchService _searchService = new();
        private List<SearchResultDisplay> _allResults = new();

        public GlobalSearchView()
        {
            InitializeComponent();
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                _ = PerformSearchAsync();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Auto-search after 2+ characters
            if (txtSearch.Text.Length >= 2)
                _ = PerformSearchAsync();
            else if (txtSearch.Text.Length == 0)
                ShowWelcome();
        }

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            await PerformSearchAsync();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
        }

        private void BtnClearAll_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            rbAll.IsChecked = true;
            ShowWelcome();
        }

        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                _ = PerformSearchAsync();
        }

        private async System.Threading.Tasks.Task PerformSearchAsync()
        {
            var query = txtSearch.Text?.Trim();
            if (string.IsNullOrEmpty(query)) { ShowWelcome(); return; }

            LoadingPanel.Visibility = Visibility.Visible;
            WelcomePanel.Visibility = Visibility.Collapsed;
            NoResultsPanel.Visibility = Visibility.Collapsed;
            ResultsPanel.Visibility = Visibility.Collapsed;
            ResultsBadge.Visibility = Visibility.Collapsed;

            try
            {
                // Get selected category filter
                int? categoryId = null;
                foreach (var rb in new[] { rbKitchen, rbToilet, rbStationary, rbFurniture, rbDigital })
                {
                    if (rb.IsChecked == true && rb.Tag is string tagStr && int.TryParse(tagStr, out int tagId))
                    {
                        categoryId = tagId;
                        break;
                    }
                }

                var rawResults = await _searchService.SearchAsync(query, categoryId);

                _allResults = rawResults.Select(r => new SearchResultDisplay
                {
                    Type = r.Type,
                    Title = r.Title,
                    SubTitle = r.SubTitle,
                    Badge = r.Badge,
                    BadgeColor = r.BadgeColor,
                    Data = r.Data
                }).ToList();

                DisplayResults(_allResults, query);
            }
            catch (Exception ex)
            {
                txtFooterStatus.Text = $"Search error: {ex.Message}";
            }
            finally
            {
                LoadingPanel.Visibility = Visibility.Collapsed;
            }
        }

        private void DisplayResults(List<SearchResultDisplay> results, string query)
        {
            if (!results.Any())
            {
                NoResultsPanel.Visibility = Visibility.Visible;
                txtNoResults.Text = $"No results found for \"{query}\"";
                txtFooterStatus.Text = $"No results for \"{query}\"";
                return;
            }

            var items = results.Where(r => r.Type == "Item").ToList();
            var persons = results.Where(r => r.Type == "Person").ToList();
            var locations = results.Where(r => r.Type == "Location").ToList();

            // Items section
            if (items.Any())
            {
                ItemsSection.Visibility = Visibility.Visible;
                ItemsResultList.ItemsSource = items;
                txtItemsHeader.Text = $"Items ({items.Count} found)";
            }
            else
            {
                ItemsSection.Visibility = Visibility.Collapsed;
            }

            // Persons section
            if (persons.Any())
            {
                PersonsSection.Visibility = Visibility.Visible;
                PersonsResultList.ItemsSource = persons;
                txtPersonsHeader.Text = $"Persons ({persons.Count} found)";
            }
            else
            {
                PersonsSection.Visibility = Visibility.Collapsed;
            }

            // Locations section
            if (locations.Any())
            {
                LocationsSection.Visibility = Visibility.Visible;
                LocationsResultList.ItemsSource = locations;
                txtLocationsHeader.Text = $"Locations ({locations.Count} found)";
            }
            else
            {
                LocationsSection.Visibility = Visibility.Collapsed;
            }

            ResultsPanel.Visibility = Visibility.Visible;
            txtResultCount.Text = $"{results.Count} results";
            ResultsBadge.Visibility = Visibility.Visible;

            int lowStockItems = items.Count(r => r.SubTitle.Contains("Stock: 0") ||
                (r.Data is Models.Item item && item.Balances.Sum(b => b.CurrentQty) <= item.MinimumStock));

            txtFooterStatus.Text = $"Found {results.Count} result(s) for \"{query}\" — " +
                                   $"{items.Count} Items, {persons.Count} Persons, {locations.Count} Locations";
        }

        private void ShowWelcome()
        {
            WelcomePanel.Visibility = Visibility.Visible;
            NoResultsPanel.Visibility = Visibility.Collapsed;
            ResultsPanel.Visibility = Visibility.Collapsed;
            ResultsBadge.Visibility = Visibility.Collapsed;
            txtFooterStatus.Text = "Enter keywords and press Search or Enter";
        }

        private void ResultItem_Click(object sender, MouseButtonEventArgs e)
        {
            // Could navigate to the specific item's register
        }
    }
}
