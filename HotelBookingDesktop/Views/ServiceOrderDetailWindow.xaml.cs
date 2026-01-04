using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingDesktop.Models.ViewModels.Order;
using HotelBookingDesktop.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace HotelBookingDesktop.Views
{
    public partial class ServiceOrderDetailWindow : Window
    {
        private readonly OrderService _orderService;
        private OrderServiceDto _order;
        private readonly Action _onOrderProcessed;

        public ServiceOrderDetailWindow(OrderServiceDto order, OrderService orderService, Action onOrderProcessed)
        {
            _order = order;
            _orderService = orderService;
            _onOrderProcessed = onOrderProcessed;

            InitializeComponent();

            OrderHeader.Text = $"Order for Room {_order.Room.RoomNumber} - {_order.User.UserName}";

            LoadItems();
        }

        private void LoadItems()
        {
            ServiceItems.Items.Clear();

            // Only show unapproved and available services
            var filteredItems = _order.Items
                .Where(x => x.IsApproved == null && x.Service?.IsAvailable == true)
                .ToList();

            if (!filteredItems.Any())
            {
                _onOrderProcessed?.Invoke();
                this.Close(); 
                return;
            }

            foreach (var item in filteredItems)
            {
                var border = new Border
                {
                    Background = Brushes.White,
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12),
                    Margin = new Thickness(0, 0, 0, 15),
                    Effect = new DropShadowEffect
                    {
                        Color = Colors.Black,
                        Direction = 320,
                        ShadowDepth = 3,
                        BlurRadius = 6,
                        Opacity = 0.1
                    }
                };

                var panel = new StackPanel();

                panel.Children.Add(new TextBlock
                {
                    Text = item.Service.Name,
                    FontSize = 16,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.Black
                });

                panel.Children.Add(new TextBlock
                {
                    Text = item.Service.Description,
                    FontSize = 13,
                    Foreground = Brushes.Gray,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 4, 0, 4)
                });

                panel.Children.Add(new TextBlock
                {
                    Text = $"Price: VNĐ {item.UnitPrice:N0}",
                    FontSize = 14,
                    FontWeight = FontWeights.Medium,
                    Foreground = Brushes.DarkGreen
                });

                // Buttons
                var buttonPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Margin = new Thickness(0, 10, 0, 0)
                };

                var acceptButton = new Button
                {
                    Content = "Accept",
                    Background = Brushes.Green,
                    Foreground = Brushes.White,
                    Padding = new Thickness(8, 4, 8, 4),
                    Margin = new Thickness(0, 0, 8, 0),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Tag = item
                };

                var declineButton = new Button
                {
                    Content = "Decline",
                    Background = Brushes.Red,
                    Foreground = Brushes.White,
                    Padding = new Thickness(8, 4, 8, 4),
                    Cursor = System.Windows.Input.Cursors.Hand,
                    Tag = item
                };

                acceptButton.Click += async (s, e) =>
                {
                    var orderItem = (OrderServiceItemDto)((Button)s).Tag;
                    var payload = new OrderApproveVM
                    {
                        orderItemId = orderItem.Id,
                        orderId = orderItem.ServiceOrderId,
                        isApproved = true
                    };
                    var result = await _orderService.ApproveService(payload);
                    if (result)
                    {
                        MessageBox.Show($"✅ Accepted: {orderItem.Service.Name}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        orderItem.IsApproved = true;
                        LoadItems(); // 🔄 Reload
                    }
                };

                declineButton.Click += async (s, e) =>
                {
                    var orderItem = (OrderServiceItemDto)((Button)s).Tag;
                    var payload = new OrderApproveVM
                    {
                        orderItemId = orderItem.Id,
                        orderId = orderItem.ServiceOrderId,
                        isApproved = false
                    };
                    var result = await _orderService.ApproveService(payload);
                    if (result)
                    {
                        MessageBox.Show($"❌ Declined: {orderItem.Service.Name}", "Declined", MessageBoxButton.OK, MessageBoxImage.Warning);
                        orderItem.IsApproved = false;
                        LoadItems(); // 🔄 Reload
                    }
                };

                buttonPanel.Children.Add(acceptButton);
                buttonPanel.Children.Add(declineButton);

                panel.Children.Add(buttonPanel);
                border.Child = panel;

                ServiceItems.Items.Add(border);
            }

            if (!filteredItems.Any())
            {
                ServiceItems.Items.Add(new TextBlock
                {
                    Text = "✅ All services in this order have been processed.",
                    FontStyle = FontStyles.Italic,
                    Foreground = Brushes.Gray,
                    FontSize = 14,
                    Margin = new Thickness(0, 10, 0, 0)
                });
            }
        }
    }
}
