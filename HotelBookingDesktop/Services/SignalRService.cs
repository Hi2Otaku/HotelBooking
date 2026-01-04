using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingAPI.Models.Entities;
using Microsoft.AspNetCore.SignalR.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Services
{
    public class SignalRService
    {
        private HubConnection _connection;

        public event Action<OrderServiceDto>? OnNewServiceOrder;

        public async Task ConnectAsync()
        {
            _connection = new HubConnectionBuilder()
                .WithUrl("https://localhost:7019/serviceOrderHub") // Update this
                .WithAutomaticReconnect()
                .Build();

            _connection.On<OrderServiceDto>("ReceiveNewServiceOrder", order =>
            {
                Console.WriteLine($"[SignalR] ✅ Received new order for Room: {order.Room}");
                Console.WriteLine($"[SignalR] ✅ Received new order for Room: {order.Room}");
                Console.WriteLine($"[SignalR] ✅ Received new order for Room: {order.Room}");
                Console.WriteLine($"[SignalR] ✅ Received new order for Room: {order.Room}");
               
                OnNewServiceOrder?.Invoke(order);
            });

            await _connection.StartAsync();
        }

        public async Task DisconnectAsync()
        {
            await _connection.StopAsync();
        }
    }
}
