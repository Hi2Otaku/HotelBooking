using HotelBookingAPI.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelBookingDesktop.Models.ViewModels.Service
{
    public class ServiceVM
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = MessageConstants.ME001)]
        [StringLength(255, ErrorMessage = MessageConstants.ME002)]
        [MinLength(1, ErrorMessage = MessageConstants.ME003)]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = MessageConstants.ME004)]
        public decimal Price { get; set; }
        [Required(ErrorMessage = MessageConstants.ME005)]
        public bool IsAvailable { get; set; } = true;

        public string ImageUrl { get; set; } = string.Empty ;
    }
}
