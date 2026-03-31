using EmbassyStockRegister.ViewModels;
using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace EmbassyStockRegister.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = (LoginViewModel)DataContext;
            _viewModel.LoginSuccessful += OnLoginSuccessful;

            // Load emblem image
            try
            {
                var uri = new Uri("pack://application:,,,/EmbassyStockRegister;component/Resources/Images/emblem.png");
                var bitmap = new BitmapImage(uri);
                EmblemImg.Source = bitmap;
                EmblemFallback.Visibility = Visibility.Collapsed;
            }
            catch
            {
                // Emblem image not found, use text fallback
                EmblemFallback.Visibility = Visibility.Visible;
            }

            // Allow window dragging
            MouseLeftButtonDown += (s, e) => DragMove();
            txtUsername.Focus();
        }

        private void OnLoginSuccessful()
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string password = txtPassword.Password;
            if (string.IsNullOrWhiteSpace(txtError.Text) || true)
            {
                // Clear any previous error visual
            }
            _viewModel.LoginCommand.Execute(password);
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key == Key.Enter)
            {
                BtnLogin_Click(this, new RoutedEventArgs());
            }
            if (e.Key == Key.Escape)
            {
                Application.Current.Shutdown();
            }
        }
    }
}
