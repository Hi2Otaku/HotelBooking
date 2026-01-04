using HotelBookingDesktop.Services;
using HotelBookingDesktop.Models.DTO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;

namespace HotelBookingDesktop.Views.Dialogs
{
    public partial class ImageManagementDialog : Window
    {
        private readonly ImageService _imageService;
        private readonly RoomDto _room;
        private List<ImageDto> _images = new();

        public string RoomInfo => $"Room: {_room.RoomNumber} - {_room.RoomTypeName}";

        public ImageManagementDialog(ImageService imageService, RoomDto room)
        {
            InitializeComponent();
            _imageService = imageService;
            _room = room;
            DataContext = this;
            Loaded += ImageManagementDialog_Loaded;
        }

        private async void ImageManagementDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadImagesAsync();
        }

        private async Task LoadImagesAsync()
        {
            try
            {
                _images = await _imageService.GetImagesByRoomIdAsync(_room.Id);
                lstImages.ItemsSource = null;
                lstImages.ItemsSource = _images;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading images: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BrowseImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Select Image File",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tiff|" +
                        "JPEG Files|*.jpg;*.jpeg|" +
                        "PNG Files|*.png|" +
                        "GIF Files|*.gif|" +
                        "BMP Files|*.bmp|" +
                        "TIFF Files|*.tiff|" +
                        "All Files|*.*",
                FilterIndex = 1,
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                txtImageUrl.Text = openFileDialog.FileName;
            }
        }

        private async void AddImage_Click(object sender, RoutedEventArgs e)
        {
            var imagePath = txtImageUrl.Text.Trim();
            if (string.IsNullOrEmpty(imagePath))
            {
                MessageBox.Show("Please enter an image URL or select a local file.", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string imageUrl = imagePath;

                // If it's a local file path, you might want to upload it to a server or convert to base64
                // For now, we'll use the path as-is (you may need to modify this based on your requirements)
                if (File.Exists(imagePath))
                {
                    // Option 1: Use file path directly (works for local testing)
                    imageUrl = imagePath;

                    // Option 2: Convert to base64 (uncomment if needed)
                    // byte[] imageBytes = File.ReadAllBytes(imagePath);
                    // string base64String = Convert.ToBase64String(imageBytes);
                    // string fileExtension = Path.GetExtension(imagePath).ToLower();
                    // string mimeType = GetMimeType(fileExtension);
                    // imageUrl = $"data:{mimeType};base64,{base64String}";

                    // Option 3: Upload to server and get URL (implement based on your backend)
                    // imageUrl = await _imageService.UploadImageAsync(imagePath);
                }

                var createImageDto = new CreateImageDto
                {
                    ImageUrl = imageUrl,
                    RoomId = _room.Id
                };

                var success = await _imageService.CreateImageAsync(createImageDto);
                if (success)
                {
                    MessageBox.Show("Image added successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    txtImageUrl.Text = string.Empty;
                    await LoadImagesAsync();
                }
                else
                {
                    MessageBox.Show("Failed to add image.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding image: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetMimeType(string fileExtension)
        {
            return fileExtension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".tiff" => "image/tiff",
                _ => "image/jpeg"
            };
        }

        private async void DeleteImage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Guid imageId)
            {
                var result = MessageBox.Show("Are you sure you want to delete this image?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var success = await _imageService.DeleteImageAsync(imageId);
                        if (success)
                        {
                            MessageBox.Show("Image deleted successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            await LoadImagesAsync();
                        }
                        else
                        {
                            MessageBox.Show("Failed to delete image.", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting image: {ex.Message}", "Error",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}