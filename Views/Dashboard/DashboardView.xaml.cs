using EmbassyStockRegister.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EmbassyStockRegister.Views.Dashboard
{
    public partial class DashboardView : UserControl
    {
        private readonly DashboardViewModel _vm;

        public DashboardView()
        {
            InitializeComponent();
            _vm = new DashboardViewModel();
            Loaded += async (s, e) =>
            {
                LoadingPanel.Visibility = Visibility.Visible;
                await _vm.LoadAsync();
                LoadingPanel.Visibility = Visibility.Collapsed;
                BindData();
            };
        }

        private void BindData()
        {
            // Summary cards
            txtTotalItems.Text = _vm.TotalItems.ToString();
            txtLowStock.Text = _vm.LowStockCount.ToString();
            txtTodayTxn.Text = _vm.TodayTransactions.ToString();
            txtCategories.Text = _vm.CategorySummaries.Count.ToString();

            // Category Cards
            CategoryGrid.Children.Clear();
            foreach (var cat in _vm.CategorySummaries)
            {
                var card = CreateCategoryCard(cat);
                CategoryGrid.Children.Add(card);
            }

            // Low Stock List
            LowStockList.ItemsSource = _vm.LowStockAlerts;

            // Recent Transactions
            RecentTxnList.ItemsSource = _vm.RecentTransactions;
        }

        private Border CreateCategoryCard(CategorySummaryItem cat)
        {
            var border = new Border
            {
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(4),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            // Parse color
            try
            {
                var color = (Color)ColorConverter.ConvertFromString(cat.ColorCode);
                var darkerColor = Color.FromRgb(
                    (byte)(color.R * 0.8),
                    (byte)(color.G * 0.8),
                    (byte)(color.B * 0.8));

                border.Background = new LinearGradientBrush(
                    new GradientStopCollection
                    {
                        new GradientStop(color, 0),
                        new GradientStop(darkerColor, 1)
                    },
                    new System.Windows.Point(0, 0),
                    new System.Windows.Point(1, 1));
            }
            catch
            {
                border.Background = new SolidColorBrush(Color.FromRgb(26, 35, 126));
            }

            border.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 8,
                ShadowDepth = 3,
                Color = Colors.Black,
                Opacity = 0.25
            };

            var sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };

            sp.Children.Add(new TextBlock
            {
                Text = cat.Icon,
                FontSize = 28,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 6)
            });

            sp.Children.Add(new TextBlock
            {
                Text = cat.DisplayName,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            });

            sp.Children.Add(new TextBlock
            {
                Text = $"{cat.TotalItems} Items",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 4)
            });

            var statusBadge = new Border
            {
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(8, 3, 8, 3),
                HorizontalAlignment = HorizontalAlignment.Center,
                Background = cat.LowStockItems > 0
                    ? new SolidColorBrush(Color.FromArgb(80, 255, 255, 255))
                    : new SolidColorBrush(Color.FromArgb(60, 255, 255, 255))
            };

            statusBadge.Child = new TextBlock
            {
                Text = cat.StatusText,
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                Foreground = cat.LowStockItems > 0
                    ? new SolidColorBrush(Colors.White)
                    : new SolidColorBrush(Color.FromRgb(200, 255, 200))
            };

            sp.Children.Add(statusBadge);
            border.Child = sp;

            return border;
        }
    }
}
