using HotelBookingDesktop.Models.DTO;
using HotelBookingDesktop.Services;
using HotelBookingDesktop.Views.Popups.Customer;
using System.Windows;
using System.Windows.Controls;

namespace HotelBookingDesktop.Views.PartialViews
{
    public partial class CustomerPage : UserControl
    {
        private readonly UserService _customerService;

        public CustomerPage(UserService customerService)
        {
            InitializeComponent();
            _customerService = customerService;
            Loaded += CustomerPage_Loaded;
        }

        private async void CustomerPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadAllCustomersAsync();
        }

        private async Task LoadAllCustomersAsync()
        {
            try
            {
                var users = await _customerService.GetAllUsersAsync();
                CustomerGrid.ItemsSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load customers:\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            var query = SearchBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                await LoadAllCustomersAsync();
                return;
            }

            try
            {
                var user = query.Contains('@')
                    ? await _customerService.GetUserByEmailAsync(query)
                    : await _customerService.GetUserByUsernameAsync(query);

                if (user is not null)
                {
                    CustomerGrid.ItemsSource = new List<UserDto> { user };
                }
                else
                {
                    MessageBox.Show("User not found.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch 
            {
                MessageBox.Show($"Not found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadAllCustomersAsync();
        }

        private async void ViewProfile_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerGrid.SelectedItem is UserDto selectedUser)
            {
                var profileWindow = new UserProfilePopup(selectedUser.Id)
                {
                    Owner = Window.GetWindow(this)
                };
                profileWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a user to view profile.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
