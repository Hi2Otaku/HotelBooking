using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Persistence;

namespace HotelBookingAPI.Services
{
    public class NotificationService (IUnitOfWork unitOfWork) 
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IGenericRepository<Notification> _notificationGenericRepository = unitOfWork.GetRepository<Notification>();
        public async Task<Notification> Add(Notification noti)
        {
            await _notificationGenericRepository.AddAsync(noti);
            await _unitOfWork.SaveChangesAsync();
            return noti;
        }

        public async Task<Notification> ChangeStatus(Guid notificationId)
        {
            var notification = await _notificationGenericRepository.GetSingleWhereAsync(m => m.Id == notificationId);
            notification.IsDeleted = true;
            await _unitOfWork.SaveChangesAsync();
            return notification;
        }
    }
}
