using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingDesktop.Models.ViewModels.Service;
using HotelBookingDesktop.Services;
using Microsoft.IdentityModel.Tokens;

namespace HotelBookingDesktop.Views.PartialViews
{
    public partial class ServicePage : UserControl
    {
        private List<ServiceDto> allServices = new();
        private List<ServiceDto> initialService = new();
        private readonly ServiceService _serviceService;
        private readonly RoomService _roomService;
        private int currentPage = 1;
        private int pageSize = 6;

        public ServicePage(ServiceService serviceService, RoomService roomService)
        {
            InitializeComponent();
            _serviceService = serviceService;
            _roomService = roomService;
            Loaded += ServicePage_Loaded;
        }

        private async void ServicePage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadServices();
            RefreshServices();
        }

        private async Task LoadServices()
        {
            var serviceList = await _serviceService.GetAllServices();
            allServices = serviceList;
            initialService = serviceList;
        }

        public void RefreshServices()
        {
            if (allServices.IsNullOrEmpty()) return;

            // Step 1: Search filter (only if not empty or placeholder)
            string keyword = SearchBox.Text?.Trim();
            var filtered = allServices;

            if (!string.IsNullOrWhiteSpace(keyword) && keyword != SearchBox.Tag?.ToString())
            {
                filtered = filtered.Where(s =>
                    s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    s.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Step 2: Status filter
            var selectedStatus = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (selectedStatus == "Available")
                filtered = filtered.Where(s => s.IsAvailable).ToList();
            else if (selectedStatus == "Disabled")
                filtered = filtered.Where(s => !s.IsAvailable).ToList();

            // Step 3: Sorting
            var sortBy = (SortByComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
            var order = (OrderComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();

            switch (sortBy)
            {
                case "Name":
                    filtered = order == "Descending"
                        ? filtered.OrderByDescending(s => s.Name).ToList()
                        : filtered.OrderBy(s => s.Name).ToList();
                    break;

                case "Price":
                    filtered = order == "Descending"
                        ? filtered.OrderByDescending(s => s.Price).ToList()
                        : filtered.OrderBy(s => s.Price).ToList();
                    break;
            }

            // Step 4: Paging
            var paged = filtered.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            ServiceItemsControl.ItemsSource = paged;

            int totalPages = Math.Max((int)Math.Ceiling((double)filtered.Count / pageSize), 1);
            PageInfo.Text = $"Page {currentPage} of {totalPages}";
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            currentPage = 1;
            RefreshServices();
        }

        private void Previous_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                RefreshServices();
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            int totalFilteredItems = ServiceItemsControl.ItemsSource is List<ServiceDto> currentFiltered
                ? currentFiltered.Count
                : allServices.Count;

            int totalPages = (int)Math.Ceiling((double)totalFilteredItems / pageSize);
            if (currentPage < totalPages)
            {
                currentPage++;
                RefreshServices();
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (tb.Text == tb.Tag?.ToString())
            {
                tb.Text = "";
                tb.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var tb = sender as TextBox;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = tb.Tag?.ToString();
                tb.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void btnAddService_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new Views.Popups.AddServiceWindow(_serviceService);
            if (addWindow.ShowDialog() == true)
            {
                _ = ReloadServicesAsync();
            }
        }

        private async Task ReloadServicesAsync()
        {
            await LoadServices();
            RefreshServices();
        }

        private void btnEditService_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (sender is Button btn && btn.DataContext is ServiceDto selectedService)
            {
                var editWindow = new Views.Popups.Service.EditServiceWindow(_serviceService, selectedService);
                editWindow.ShowDialog();
            }
        }

        private async void btnDeleteService_Click(object sender, RoutedEventArgs e)
        {
            string message = "Are you sure you want to delete this service?";
            string title = "Confirm Delete";
            if (YesNoPopUp(message, title))
            {
                if (sender is Button btn && btn.DataContext is ServiceDto selectedService)
                {
                    var result = await _serviceService.DeleteService(selectedService.Id);
                    if (result)
                    {
                        MessageBox.Show("Deleted successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        await ReloadServicesAsync();
                    }
                    else
                    {
                        MessageBox.Show("Delete failed", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private async void btnChangeServiceStatus_Click(object sender, RoutedEventArgs e)
        {
            string message = "Change this service status?";
            string title = "Changing status";

            if (YesNoPopUp(message, title))
            {
                if (sender is Button btn && btn.DataContext is ServiceDto selectedService)
                {
                    var newStatus = !selectedService.IsAvailable;

                    ServiceStatusVM serviceStatusVM = new ServiceStatusVM()
                    {
                        serviceId = selectedService.Id,
                        status = newStatus
                    };

                    var result = await _serviceService.UpdateServiceStatus(serviceStatusVM);

                    if (result)
                    {
                        selectedService.IsAvailable = newStatus;
                        RefreshServices();

                        MessageBox.Show("Status changed successfully", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Change failed", "Failed", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }

        private void ServiceCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is ServiceDto selectedService)
            {
                var detailWindow = new Views.Popups.ServiceDetailWindow(selectedService, _serviceService, _roomService);
                detailWindow.ShowDialog();
            }
        }

        private bool YesNoPopUp(string message, string title)
        {
            var confirmResult = MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question);
            return confirmResult == MessageBoxResult.Yes;
        }
    }
}
