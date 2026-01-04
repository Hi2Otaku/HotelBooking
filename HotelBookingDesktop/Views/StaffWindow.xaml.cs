using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingAPI.Models.Entities;
using HotelBookingDesktop.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using HotelBookingDesktop.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Controls.Primitives;
using AutoMapper;
using Microsoft.IdentityModel.Tokens;

namespace HotelBookingDesktop.Views
{
    /// <summary>
    /// Interaction logic for StaffWindow.xaml
    /// </summary>
    public partial class StaffWindow : Window
    {
        private readonly OrderService _orderService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenStorage _tokenStorage;
        private readonly IApiService _apiService;
        private readonly IMapper _mapper;
        private readonly SignalRService _signalRService;
        public StaffWindow(OrderService orderService, IHttpClientFactory httpClientFactory, ITokenStorage tokenStorage, IApiService apiService, IMapper mapper, SignalRService signalRService)
        {
            InitializeComponent();
            _orderService = orderService;
            _httpClientFactory = httpClientFactory;
            _mapper = mapper;
            _tokenStorage = tokenStorage;
            _apiService = apiService;
            _signalRService = signalRService;
            _signalRService.OnNewServiceOrder += (newOrder) =>
            {
                Dispatcher.Invoke(() =>
                {
                    var card = CreateServiceOrderCard(newOrder);
                    ServiceCardPanel.Children.Add(card);
                });
            };
            Loaded += async (_, __) =>
            {
                await _signalRService.ConnectAsync();

                LoadServiceRequests();
            };

            LoadServiceRequests();
        }
        private async void LoadServiceRequests()
        {
            var result = await _orderService.GetAllOrders();

            var filteredOrders = result
                .Where(order => order.Items.Any(item => item.IsApproved == null))
                .ToList();

            ServiceCardPanel.Children.Clear();

            if (!filteredOrders.Any())
            {
                ServiceCardPanel.Children.Add(new TextBlock
                {
                    Text = "All orders have been processed.",
                    FontSize = 16,
                    Foreground = Brushes.Gray,
                    Margin = new Thickness(20)
                });
                return;
            }

            foreach (var service in filteredOrders)
            {
                var card = CreateServiceOrderCard(service);
                ServiceCardPanel.Children.Add(card);
            }
        }
        private Border CreateServiceOrderCard(OrderServiceDto order)
        {
            var card = new Border
            {
                Margin = new Thickness(10),
                Background = Brushes.White,
                CornerRadius = new CornerRadius(15),
                Padding = new Thickness(12),
                Width = 320,
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand, // show hand cursor on hover
                Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    Direction = 270,
                    ShadowDepth = 4,
                    Opacity = 0.2,
                    BlurRadius = 8
                }
            };

            var defaultBrush = Brushes.White;
            var hoverBrush = new SolidColorBrush(Color.FromRgb(245, 245, 245)); // light gray

            // Hover effect
            card.MouseEnter += (s, e) => card.Background = hoverBrush;
            card.MouseLeave += (s, e) => card.Background = defaultBrush;

            // Click event
            card.MouseLeftButtonUp += (s, e) =>
            {
                var detailWindow = new ServiceOrderDetailWindow(order, _orderService, LoadServiceRequests);
                detailWindow.ShowDialog();
            };

            var stack = new StackPanel
            {
                Margin = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Stretch
            };

            stack.Children.Add(new TextBlock
            {
                Text = $"Room: {order.Room.RoomNumber}",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                Margin = new Thickness(0, 0, 0, 2)
            });

            stack.Children.Add(new TextBlock
            {
                Text = $"Customer: {order.User.UserName}",
                FontSize = 13,
                Foreground = Brushes.Gray,
                Margin = new Thickness(0, 0, 0, 10)
            });

            foreach (var item in order.Items)
            {
                var itemStack = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };

                if (!string.IsNullOrEmpty(item.Service.ImageUrl))
                {
                    var image = new System.Windows.Controls.Image
                    {
                        Source = new BitmapImage(new Uri(item.Service.ImageUrl, UriKind.RelativeOrAbsolute)),
                        Height = 100,
                        Stretch = Stretch.UniformToFill,
                        Margin = new Thickness(0, 0, 0, 5)
                    };

                    var imageContainer = new Border
                    {
                        CornerRadius = new CornerRadius(8),
                        ClipToBounds = true,
                        Child = image
                    };

                    itemStack.Children.Add(imageContainer);
                }

                itemStack.Children.Add(new TextBlock
                {
                    Text = item.Service.Name,
                    FontWeight = FontWeights.SemiBold,
                    FontSize = 14
                });

                itemStack.Children.Add(new TextBlock
                {
                    Text = $"Price: VNĐ {item.Service.Price:N0}",
                    FontSize = 13,
                    Foreground = Brushes.Gray
                });

                stack.Children.Add(itemStack);
                stack.Children.Add(new Separator { Margin = new Thickness(0, 5, 0, 5) });
            }

            var total = order.Items.Sum(x => x.UnitPrice);
            stack.Children.Add(new TextBlock
            {
                Text = $"Total: VNĐ {total:N0}",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 5, 0, 10)
            });

            card.Child = stack;
            return card;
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
    }
}
