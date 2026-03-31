using EmbassyStockRegister.Data;
using EmbassyStockRegister.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;
using System.Windows.Input;

namespace EmbassyStockRegister.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isLoggingIn = false;

        public string Username
        {
            get => _username;
            set => SetField(ref _username, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetField(ref _errorMessage, value);
        }

        public bool IsLoggingIn
        {
            get => _isLoggingIn;
            set => SetField(ref _isLoggingIn, value);
        }

        public ICommand LoginCommand { get; }

        public event Action? LoginSuccessful;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(ExecuteLogin, CanLogin);
        }

        private bool CanLogin(object? parameter) => !IsLoggingIn;

        private async void ExecuteLogin(object? parameter)
        {
            string password = parameter as string ?? string.Empty;

            if (string.IsNullOrWhiteSpace(Username))
            {
                ErrorMessage = "Please enter your username.";
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Please enter your password.";
                return;
            }

            IsLoggingIn = true;
            ErrorMessage = string.Empty;

            try
            {
                using var db = new AppDbContext();
                var user = await db.Users.FirstOrDefaultAsync(u =>
                    u.Username == Username && u.IsActive);

                if (user == null)
                {
                    ErrorMessage = "Invalid username or password.";
                    return;
                }

                if (!PasswordHelper.Verify(password, user.PasswordHash))
                {
                    ErrorMessage = "Invalid username or password.";
                    return;
                }

                user.LastLogin = DateTime.Now;
                await db.SaveChangesAsync();

                SessionHelper.CurrentUser = user;
                LoginSuccessful?.Invoke();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Login failed: {ex.Message}";
            }
            finally
            {
                IsLoggingIn = false;
            }
        }
    }
}
