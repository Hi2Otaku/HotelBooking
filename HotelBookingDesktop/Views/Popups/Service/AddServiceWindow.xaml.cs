using HotelBookingDesktop.Services;
using HotelBookingDesktop.Models.ViewModels.Service;
using System.Windows;
using HotelBookingDesktop.Views.PartialViews;


namespace HotelBookingDesktop.Views.Popups
{
    public partial class AddServiceWindow : Window
    {
        private readonly ServiceService _serviceService;

        public AddServiceWindow(ServiceService serviceService)
        {
            InitializeComponent();
            _serviceService = serviceService;
        }

        private async void Submit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ServiceNameBox.Text) ||
                string.IsNullOrWhiteSpace(PriceBox.Text) ||
                !decimal.TryParse(PriceBox.Text, out var price))
            {
                MessageBox.Show("Please enter valid service name and price.");
                return;
            }

            var dto = new ServiceVM
            {
                Name = ServiceNameBox.Text.Trim(),
                Description = DescriptionBox.Text.Trim(),
                Price = price,
                ImageUrl = ImageUrlBox.Text.Trim(),
                IsAvailable = IsAvailableCheckBox.IsChecked == true
            };

            var result = await _serviceService.CreateService(dto);

            if (result != null)
            {
                MessageBox.Show("Service added successfully.");
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to add service.");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
