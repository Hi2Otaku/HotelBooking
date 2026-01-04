using HotelBookingDesktop.Services;
using HotelBookingDesktop.Models.DTO;
using System.Windows;
using System.Windows.Controls;
using System.Globalization;
using HotelBookingDesktop.Views.Dialogs;

namespace HotelBookingDesktop.Views.PartialViews
{
    public partial class RoomPage : UserControl
    {
        private readonly RoomService _roomService;
        private readonly RoomTypeService _roomTypeService;
        private List<RoomTypeDto> _roomTypes = new();
        private List<RoomDto> _allRooms = new();

        private readonly ImageService _imageService;

        public RoomPage(RoomService roomService, RoomTypeService roomTypeService, ImageService imageService)
        {
            InitializeComponent();
            _roomService = roomService;
            _roomTypeService = roomTypeService;
            _imageService = imageService;
            Loaded += RoomPage_Loaded;
        }

        private async void RoomPage_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadRoomTypesAsync();
            await LoadRoomsAsync();
        }

        private async Task LoadRoomTypesAsync()
        {
            try
            {
                _roomTypes = await _roomService.GetRoomTypesAsync();

                var allRoomTypes = new List<RoomTypeDto>
                {
                    new RoomTypeDto { Id = Guid.Empty, Description = "All Room Types" }
                };
                allRoomTypes.AddRange(_roomTypes);

                cmbRoomType.ItemsSource = allRoomTypes;
                cmbRoomType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading room types: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadRoomsAsync()
        {
            try
            {
                var rooms = await _roomService.GetAllRoomsWithODataAsync();

                if (rooms == null || !rooms.Any())
                {
                    rooms = await _roomService.GetAllRoomsAsync();
                }

                _allRooms = rooms ?? new List<RoomDto>();

                RoomGrid.ItemsSource = null;
                RoomGrid.ItemsSource = _allRooms;
                foreach (var room in _allRooms)
                {
                    room.ImageCount = await _imageService.GetImageCountByRoomIdAsync(room.Id);
                }
                if (!_allRooms.Any())
                {
                    MessageBox.Show("No rooms found. Please check your API connection and ensure there is data in the database.",
                                  "No Data", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading rooms: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var filterOptions = new ODataFilterOptions
                {
                    RoomNumber = txtRoomNumber.Text.Trim(),
                    RoomId = txtRoomId.Text.Trim(),
                    RoomTypeId = cmbRoomType.SelectedValue as Guid? != Guid.Empty ? cmbRoomType.SelectedValue as Guid? : null,
                    MinPrice = ParseDecimal(txtMinPrice.Text),
                    MaxPrice = ParseDecimal(txtMaxPrice.Text),
                    MinRating = ParseDouble(txtMinRating.Text),
                    IsAvailable = chkAvailableOnly.IsChecked == true ? true : (bool?)null,
                    WithRatingOnly = chkWithRatingOnly.IsChecked == true,
                    MinCapacity = ParseInt(txtMinCapacity.Text),
                    MaxCapacity = ParseInt(txtMaxCapacity.Text)
                };

                var rooms = await _roomService.SearchRoomsWithODataAsync(filterOptions);

                if (rooms == null || !rooms.Any())
                {
                    rooms = await _roomService.SearchRoomsWithODataAsync_Alternative(filterOptions);
                }

                if (rooms == null || !rooms.Any())
                {
                    rooms = ApplyClientSideFilter(filterOptions);
                }

                RoomGrid.ItemsSource = null;
                RoomGrid.ItemsSource = rooms;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching rooms: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<RoomDto> ApplyClientSideFilter(ODataFilterOptions filterOptions)
        {
            var filteredRooms = _allRooms.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(filterOptions.RoomNumber))
            {
                filteredRooms = filteredRooms.Where(r => r.RoomNumber.Contains(filterOptions.RoomNumber, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filterOptions.RoomId))
            {
                filteredRooms = filteredRooms.Where(r => r.RoomId.Contains(filterOptions.RoomId, StringComparison.OrdinalIgnoreCase));
            }

            if (filterOptions.RoomTypeId.HasValue && filterOptions.RoomTypeId != Guid.Empty)
            {
                filteredRooms = filteredRooms.Where(r => r.RoomTypeId == filterOptions.RoomTypeId);
            }

            if (filterOptions.MinPrice.HasValue)
            {
                filteredRooms = filteredRooms.Where(r => r.PricePerNight >= filterOptions.MinPrice);
            }

            if (filterOptions.MaxPrice.HasValue)
            {
                filteredRooms = filteredRooms.Where(r => r.PricePerNight <= filterOptions.MaxPrice);
            }

            if (filterOptions.MinRating.HasValue)
            {
                filteredRooms = filteredRooms.Where(r => r.AverageRating >= filterOptions.MinRating);
            }

            if (filterOptions.IsAvailable.HasValue)
            {
                filteredRooms = filteredRooms.Where(r => r.IsAvailable == filterOptions.IsAvailable);
            }

            if (filterOptions.MinCapacity.HasValue)
            {
                filteredRooms = filteredRooms.Where(r => r.Capacity >= filterOptions.MinCapacity);
            }

            if (filterOptions.MaxCapacity.HasValue)
            {
                filteredRooms = filteredRooms.Where(r => r.Capacity <= filterOptions.MaxCapacity);
            }

            return filteredRooms.ToList();
        }

        private int? ParseInt(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            if (int.TryParse(text, out int result))
                return result;

            return null;
        }

        private async void ClearFilter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                txtRoomNumber.Text = string.Empty;
                txtRoomId.Text = string.Empty;
                txtMinPrice.Text = string.Empty;
                txtMaxPrice.Text = string.Empty;
                txtMinRating.Text = string.Empty;
                txtMinCapacity.Text = string.Empty;
                txtMaxCapacity.Text = string.Empty;
                chkAvailableOnly.IsChecked = false;
                chkWithRatingOnly.IsChecked = false;
                cmbRoomType.SelectedIndex = 0;

                await LoadRoomsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing filters: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private decimal? ParseDecimal(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result))
                return result;

            return null;
        }

        private double? ParseDouble(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                return result;

            return null;
        }

        private async void Refresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadRoomTypesAsync();
            await LoadRoomsAsync();
        }

        private async void AddRoom_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var addRoomDialog = new AddRoomDialog(_roomService, _roomTypeService);
                addRoomDialog.Owner = Window.GetWindow(this);

                bool? result = addRoomDialog.ShowDialog();

                if (result == true)
                {
                    await LoadRoomsAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while opening the add room dialog: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void EditRoom_Click(object sender, RoutedEventArgs e)
        {
            if (RoomGrid.SelectedItem is not RoomDto selectedRoom)
            {
                MessageBox.Show("Please select a room to edit.", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var freshRoom = await _roomService.GetByIdWithRatingAsync(selectedRoom.Id);
                if (freshRoom == null)
                {
                    freshRoom = selectedRoom;
                }

                var editRoomDialog = new EditRoomDialog(_roomService, _roomTypeService, freshRoom);
                editRoomDialog.Owner = Window.GetWindow(this);

                bool? result = editRoomDialog.ShowDialog();

                if (result == true)
                {
                    var currentSearchResults = RoomGrid.ItemsSource as List<RoomDto>;

                    await LoadRoomsAsync();

                    var updatedRooms = await _roomService.GetAllRoomsWithODataAsync();
                    if (updatedRooms == null || !updatedRooms.Any())
                    {
                        updatedRooms = await _roomService.GetAllRoomsAsync();
                    }
                    _allRooms = updatedRooms ?? new List<RoomDto>();

                    if (currentSearchResults != null && currentSearchResults.Count != _allRooms.Count)
                    {
                        var updatedRoom = _allRooms.FirstOrDefault(r => r.Id == selectedRoom.Id);
                        if (updatedRoom != null)
                        {
                            var index = currentSearchResults.FindIndex(r => r.Id == selectedRoom.Id);
                            if (index >= 0)
                            {
                                currentSearchResults[index] = updatedRoom;
                                RoomGrid.ItemsSource = null;
                                RoomGrid.ItemsSource = currentSearchResults;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while editing the room: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async void ViewImageDetails_Click(object sender, RoutedEventArgs e)
        {
            if (RoomGrid.SelectedItem is not RoomDto selectedRoom)
            {
                MessageBox.Show("Please select a room to view images.", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var imageDialog = new ImageManagementDialog(_imageService, selectedRoom);
                imageDialog.Owner = Window.GetWindow(this);
                imageDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening image management dialog: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private async void DeleteRoom_Click(object sender, RoutedEventArgs e)
        {
            if (RoomGrid.SelectedItem is not RoomDto selectedRoom)
            {
                MessageBox.Show("Please select a room to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Are you sure you want to delete room '{selectedRoom.RoomNumber}'?",
                                        "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                var success = await _roomService.DeleteRoomAsync(selectedRoom.Id);
                if (success)
                {
                    MessageBox.Show("Room deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    await LoadRoomsAsync();
                }
                else
                {
                    MessageBox.Show("Failed to delete room.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting room: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}