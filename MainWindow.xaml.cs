using EmbassyStockRegister.Helpers;
using EmbassyStockRegister.Views.Dashboard;
using EmbassyStockRegister.Views.Masters;
using EmbassyStockRegister.Views.Reports;
using EmbassyStockRegister.Views.Search;
using EmbassyStockRegister.Views.Stock;
using System;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace EmbassyStockRegister
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer _clockTimer;
        private string _currentPage = string.Empty;

        public MainWindow()
        {
            InitializeComponent();

            // Set user info
            txtUserName.Text = SessionHelper.CurrentUsername;
            txtLoggedUser.Text = $"Logged in as:\n{SessionHelper.CurrentUsername}";

            // Clock timer
            _clockTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _clockTimer.Tick += (s, e) =>
            {
                txtClock.Text = DateTime.Now.ToString("dd MMM yyyy  HH:mm:ss");
            };
            _clockTimer.Start();
            txtClock.Text = DateTime.Now.ToString("dd MMM yyyy  HH:mm:ss");

            // Load emblem
            try
            {
                var uri = new Uri("pack://application:,,,/EmbassyStockRegister;component/Resources/Images/emblem.png");
                SideEmblem.Source = new BitmapImage(uri);
                SideEmblemFallback.Visibility = Visibility.Collapsed;
            }
            catch
            {
                SideEmblemFallback.Visibility = Visibility.Visible;
            }

            // Navigate to Dashboard on startup
            NavigateTo("Dashboard");
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button btn && btn.Tag is string tag)
            {
                NavigateTo(tag);
            }
        }

        private void NavigateTo(string page)
        {
            _currentPage = page;
            object? view = null;
            string title = "Dashboard";

            switch (page)
            {
                case "Dashboard":
                    view = new DashboardView();
                    title = "🏠  Dashboard";
                    break;

                case "Kitchen":
                    var kitchenView = new StockRegisterView();
                    kitchenView.LoadCategory(1, "🍽️  Kitchen Consumables");
                    view = kitchenView;
                    title = "🍽️  Kitchen Consumables";
                    break;

                case "Toilet":
                    var toiletView = new StockRegisterView();
                    toiletView.LoadCategory(2, "🚻  Toilet Consumables");
                    view = toiletView;
                    title = "🚻  Toilet Consumables";
                    break;

                case "Stationary":
                    var stationaryView = new StockRegisterView();
                    stationaryView.LoadCategory(3, "✏️  Stationary");
                    view = stationaryView;
                    title = "✏️  Stationary";
                    break;

                case "Furniture":
                    var furnitureView = new StockRegisterView();
                    furnitureView.LoadCategory(4, "🪑  Furniture & Fixture");
                    view = furnitureView;
                    title = "🪑  Furniture & Fixture";
                    break;

                case "Digital":
                    var digitalView = new StockRegisterView();
                    digitalView.LoadCategory(5, "💻  Digital Assets");
                    view = digitalView;
                    title = "💻  Digital Assets";
                    break;

                case "Persons":
                    view = new PersonMasterView();
                    title = "👥  Persons Master";
                    break;

                case "Locations":
                    view = new LocationMasterView();
                    title = "📍  Locations Master";
                    break;

                case "ItemsMaster":
                    view = new ItemMasterView();
                    title = "📦  Items Master";
                    break;

                case "Reports":
                    view = new ReportsView();
                    title = "📊  Reports";
                    break;

                case "Search":
                    view = new GlobalSearchView();
                    title = "🔍  Global Search";
                    break;
            }

            if (view != null)
            {
                MainContent.Content = view;
                txtPageTitle.Text = title;
                txtStatusMsg.Text = $"Viewing: {title.Replace("  ", " ").TrimStart('🏠','🍽','🚻','✏','🪑','💻','👥','📍','📦','📊','🔍',' ')}";
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _clockTimer.Stop();
                SessionHelper.CurrentUser = null;
                var loginWindow = new Views.LoginWindow();
                loginWindow.Show();
                Close();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            _clockTimer.Stop();
            base.OnClosed(e);
        }
    }
}
