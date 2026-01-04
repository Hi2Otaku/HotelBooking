using HotelBookingDesktop.Models.DTO;
using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace HotelBookingDesktop.Views
{
    public partial class LoginWindow : Window
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenStorage _tokenStorage;

        public LoginWindow(IHttpClientFactory httpClientFactory, ITokenStorage tokenStorage)
        {
            InitializeComponent();
            _httpClientFactory = httpClientFactory;
            _tokenStorage = tokenStorage;
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameBox.Text;
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username and password cannot be empty.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var client = _httpClientFactory.CreateClient("api");

            try
            {
                var loginDto = new LoginDto
                {
                    Login = username,
                    Password = password
                };

                var response = await client.PostAsJsonAsync("auth/login", loginDto);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Login failed: {error}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();

                if (tokenResponse == null || string.IsNullOrWhiteSpace(tokenResponse.AccessToken))
                {
                    MessageBox.Show("Invalid response from server.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var token = tokenResponse.AccessToken;

                if (!JwtHelper.IsAuthenticated(token))
                {
                    MessageBox.Show("Invalid or expired token received.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!JwtHelper.IsRole(token, "admin") && !JwtHelper.IsRole(token, "staff"))
                {
                    MessageBox.Show("Access denied. Admins and Staffs only.\nFor customer, please use the web version.", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);

                    return;
                }

                _tokenStorage.SetToken(token);
                if(JwtHelper.IsRole(token, "admin"))
                {
                    var main = App.Services.GetRequiredService<MainWindow>();
                    main.Show();
                    Close();
                }
                else 
                {
                    var staff = App.Services.GetRequiredService<StaffWindow>();
                    staff.Show();
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login failed:\n{ex}", "Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public class TokenResponse
        {
            public string AccessToken { get; set; } = string.Empty;
        }
    }

}
