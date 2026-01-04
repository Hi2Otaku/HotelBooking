using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Models.ViewModels.Service
{
    public class ServiceStatusVM
    {
        public Guid serviceId { get; set; }
        public bool status { get; set; } = false;
    }
}
