using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingAPI.Models.Entities;
using Microsoft.AspNetCore.SignalR;

namespace HotelBookingAPI.Extensions
{
    public class ServiceOrderHub : Hub
    {
        public async Task NotifyNewOrder(OrderServiceDto order)
        {
            await Clients.All.SendAsync("ReceiveNewServiceOrder", order);
        }
    }
}
