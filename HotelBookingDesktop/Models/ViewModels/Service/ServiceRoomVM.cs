using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Models.ViewModels.Service
{
    public class ServiceRoomVM
    {
        public Guid ServiceId { get; set; }
        public List<Guid> SelectedRoomIds { get; set; } = new List<Guid>();
    }
}
