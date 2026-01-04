using HotelBookingDesktop.Extensions;
using HotelBookingDesktop.Interfaces;
using HotelBookingDesktop.Views;
using HotelBookingDesktop.Views.PartialViews;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows;

namespace HotelBookingDesktop.Views
{
    public partial class MainWindow : Window
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenStorage _tokenStorage;
        private readonly IApiService _apiService;

        public MainWindow(IHttpClientFactory httpClientFactory, ITokenStorage tokenStorage, IApiService apiService)
        {
            InitializeComponent();

            _httpClientFactory = httpClientFactory;
            _tokenStorage = tokenStorage;
            _apiService = apiService;

            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var token = _tokenStorage.GetToken();

            if (!JwtHelper.IsAuthenticated(token))
            {
                MessageBox.Show("Token expired or invalid. Redirecting to login.");
                GoToLogin();
                return;
            }

            var username = JwtHelper.GetUsername(token);
            var email = JwtHelper.GetEmail(token);

            UsernameBlock.Text = $"Welcome, {username} ({email})";

            // Load default page
            var roomPage = App.Services.GetRequiredService<RoomPage>();
            ContentArea.Content = roomPage;
        }

        private async void Logout_Click(object sender, RoutedEventArgs e)
        {
            var token = _tokenStorage.GetToken();
            var client = _httpClientFactory.CreateClient("api");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var response = await client.PostAsync("auth/logout", null);
                _tokenStorage.ClearToken();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Logout failed: " + ex.Message, "Error");
            }

            GoToLogin();
        }

        private void GoToLogin()
        {
            var login = App.Services.GetRequiredService<LoginWindow>();
            login.Show();
            Close();
        }

        private void RoomButton_Click(object sender, RoutedEventArgs e)
        {
            var page = App.Services.GetRequiredService<RoomPage>();
            ContentArea.Content = page;
        }

        private void CustomerButton_Click(object sender, RoutedEventArgs e)
        {
            var page = App.Services.GetRequiredService<CustomerPage>();
            ContentArea.Content = page;
        }

        private void ServiceButton_Click(object sender, RoutedEventArgs e)
        {
            var page = App.Services.GetRequiredService<ServicePage>();
            ContentArea.Content = page;
        }
		private void BookingButton_Click(object sender, RoutedEventArgs e)
		{
			var page = App.Services.GetRequiredService<BookingPage>();
			ContentArea.Content = page;
		}
	}
}
