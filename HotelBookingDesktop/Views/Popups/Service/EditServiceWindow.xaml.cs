using HotelBookingAPI.Models.DTO.Service;
using HotelBookingDesktop.Models.ViewModels.Service;
using HotelBookingDesktop.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace HotelBookingDesktop.Views.Popups.Service
{
    /// <summary>
    /// Interaction logic for EditServiceWindow.xaml
    /// </summary>
    public partial class EditServiceWindow : Window
    {
        private readonly ServiceService _serviceService;
        private readonly ServiceDto _serviceDto;
        public EditServiceWindow(ServiceService serviceService, ServiceDto serviceDto)
        {
            InitializeComponent();
            _serviceDto = serviceDto;
            ServiceNameBox.Text = _serviceDto!.Name;
            DescriptionBox.Text = _serviceDto.Description;
            PriceBox.Text = _serviceDto.Price.ToString();
            ImageUrlBox.Text = _serviceDto.ImageUrl;
            IsAvailableCheckBox.IsChecked = _serviceDto.IsAvailable;
            _serviceService = serviceService;
            
        }

        private async void submitEdit_Click(object sender, RoutedEventArgs e)
        {
            ServiceVM serviceVM = new ServiceVM()
            {
                Id = _serviceDto.Id,
                Name = ServiceNameBox.Text,
                Description = DescriptionBox.Text,
                Price = Decimal.Parse(PriceBox.Text),
                IsAvailable = IsAvailableCheckBox.IsChecked!.Value,
                ImageUrl = ImageUrlBox.Text,
            };
            var result = await _serviceService.UpdateService(serviceVM);
            if (result) MessageBox.Show("Edited successfully",
                                        "Success",
                                        MessageBoxButton.OK);

            else MessageBox.Show("Edit failed",
                                 "Failed",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Warning);

        }

        private void cancelEdit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
