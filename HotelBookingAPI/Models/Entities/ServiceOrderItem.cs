using HotelBookingAPI.Models.BaseEntities;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelBookingAPI.Models.Entities
{
    public class ServiceOrderItem : BaseAuditableEntity
    {
        [ForeignKey(nameof(ServiceOrder))]
        public Guid ServiceOrderId { get; set; }

        [ForeignKey(nameof(Service))]
        public Guid ServiceId { get; set; }

        public decimal UnitPrice { get; set; }

        public bool? IsApproved { get; set; }
        public virtual ServiceOrder? ServiceOrder { get; set; }
        public virtual Service? Service { get; set; }
    }
}
