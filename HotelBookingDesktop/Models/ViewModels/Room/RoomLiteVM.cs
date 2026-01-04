using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Models.ViewModels.Room
{
    public class RoomLiteVM
    {
        public Guid Id { get; set; }
        public string RoomId { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}
