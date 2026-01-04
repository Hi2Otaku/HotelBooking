using HotelBookingAPI.Models.DTO.Service;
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

namespace HotelBookingDesktop.Views.Popups
{
    public partial class ServiceDetailWindow : Window
    {
        private readonly ServiceService _serviceService;
        private readonly RoomService _roomService;
        private readonly ServiceDto _serviceDto;

        public ServiceDetailWindow(ServiceDto service,ServiceService serviceService, RoomService roomService)
        {
            InitializeComponent();
            _serviceService = serviceService;
            _roomService = roomService;
            _serviceDto = service;
            NameText.Text = service.Name;
            DescriptionText.Text = service.Description;
            PriceText.Text = $"Price: {service.Price:N0} VND";
            StatusText.Text = service.IsAvailable ? "Available" : "Disabled";
            ImagePreview.Source = new BitmapImage(new Uri(service.ImageUrl, UriKind.RelativeOrAbsolute));
        }
        private async void btnAdjustServiceInRoom_Click(object sender, RoutedEventArgs e)
        {
            var allRooms = await _roomService.GetAllRoomsLite(); //roomLiteVM
            //var assignedRoomIds = allRooms.Select(r => r.Id).ToList();
            var currentServiceWithRoom = await _serviceService.GetServiceDetailById(_serviceDto.Id);
            var serviceInRoom = new Views.Popups.ServicesInRoomWindow(_serviceService,allRooms,currentServiceWithRoom);
            serviceInRoom.ShowDialog();


        }
    }
}
