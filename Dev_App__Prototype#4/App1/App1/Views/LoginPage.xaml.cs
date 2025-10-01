using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using App1.Services;
using App1.Models;

namespace App1.Views
{
    public sealed partial class LoginPage : Page
    {
        private readonly AuthService _auth = new AuthService();

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClick(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text?.Trim() ?? string.Empty;
            string password = PasswordBox.Password ?? string.Empty;
            string department = (DepartmentBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? string.Empty;

            var user = await _auth.LoginAsync(username, password, department);
            if (user == null)
            {
                ErrorText.Text = "Veuillez remplir tous les champs.";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            AppState.Current.CurrentUser = user;
            Frame.Navigate(typeof(GamePage));
        }
    }
}



