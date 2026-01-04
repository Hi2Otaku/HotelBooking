using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingDesktop.Models.ViewModels.Room;
using HotelBookingDesktop.Models.ViewModels.Service;
using HotelBookingDesktop.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace HotelBookingDesktop.Views.Popups
{
    public partial class ServicesInRoomWindow : Window
    {
        public List<RoomLiteVM> SelectedRooms { get; private set; } = new();
        private List<Guid> _preAssignedRoomIds;
        private readonly ServiceService _serviceService;
        private readonly List<RoomLiteVM> _allRooms;
        private readonly ServiceDetailDto _currentService;
        public ServicesInRoomWindow(ServiceService serviceService, List<RoomLiteVM> allRooms,ServiceDetailDto currentService)
        {          
            InitializeComponent();
            _serviceService = serviceService;
            _allRooms = allRooms;
            _preAssignedRoomIds = currentService.Rooms.Select(r => r.Id).ToList();
            _currentService = currentService;
            DataContext = this;
            LoadRooms();
        }

        private void LoadRooms()
        {
            RoomPanel.Children.Clear();
            SelectedRooms.Clear();

            foreach (var room in _allRooms)
            {
                var isAssigned = _preAssignedRoomIds.Contains(room.Id);
                var btn = new Button
                {
                    Style = (Style)FindResource("FancyRoundedButton"),
                    Content = $"{room.RoomNumber}\n{(room.IsAvailable ? "Available" : "Not Available")}",
                    Margin = new Thickness(5),
                    Width = 100,
                    Height = 70,
                    Tag = room,
                    Background = isAssigned ? Brushes.Green : Brushes.LightGray,
                    Foreground = Brushes.Black,
                    FontWeight = FontWeights.Bold,
                   // TextAlignment = TextAlignment.Center,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    //IsEnabled = room.IsAvailable
                };

                if (isAssigned)
                    SelectedRooms.Add(room);

                btn.Click += RoomButton_Click;
                RoomPanel.Children.Add(btn);
            }
        }

        private void RoomButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is RoomLiteVM room)
            {
                if (SelectedRooms.Contains(room))
                {
                    SelectedRooms.Remove(room);
                    btn.Background = Brushes.LightGray;
                }
                else
                {
                    SelectedRooms.Add(room);
                    btn.Background = Brushes.Green;
                    btn.Foreground = Brushes.White;
                }
            }
        }

        private async void btnSaveToAllRooms_Click(object sender, RoutedEventArgs e)
        {
            string message = "Are you sure you want to assign this service to all rooms?";
            string title = "Confirm Assignment";
            if (YesNoPopUp(message, title))
            {
                var result = await _serviceService.AssignToAllRooms(_currentService.Id);
                if (result)
                {
                    MessageBox.Show("Assigned successfully",
                                            "Success",
                                            MessageBoxButton.OK);
                    _preAssignedRoomIds = _allRooms.Select(x => x.Id).ToList();
                    LoadRooms();
                }
                else MessageBox.Show("Assigned failed",
                                     "Failed",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Warning);

            }
        }

        private async void btnSaveServiceAssign_Click(object sender, RoutedEventArgs e)
        {          
            string message = "Are you sure you want to assign this service to the selected rooms?";
            string title = "Confirm Assignment";
            if (YesNoPopUp(message, title))
            {
                ServiceRoomVM serviceRoomVM = new ServiceRoomVM();
                serviceRoomVM.ServiceId = _currentService.Id;
                serviceRoomVM.SelectedRoomIds = SelectedRooms.Select(r => r.Id).ToList();
                var result = await _serviceService.AssignServiceToRoom(serviceRoomVM);
                if (result) MessageBox.Show("Assigned successfully",
                                            "Success",
                                            MessageBoxButton.OK);
                else MessageBox.Show("Assigned failed",
                                    "Failed",
                                     MessageBoxButton.OK,
                                     MessageBoxImage.Warning);
                // DialogResult = true;
            }      
        }

        private void btnCancelAssign_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private bool YesNoPopUp(string message, string title)
        {
            var confirmResult = MessageBox.Show(message,
                                                 title,
                                                 MessageBoxButton.YesNo,
                                                 MessageBoxImage.Question);
            return confirmResult == MessageBoxResult.Yes;       

        }

    }
}
