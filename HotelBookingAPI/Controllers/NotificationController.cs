using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class NotificationController (NotificationService notificationService, IHttpContextAccessor httpContextAccessor) : Controller
    {
        private readonly NotificationService _notificationService = notificationService;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Notification notification)
        {
            var result = await _notificationService.Add(notification);
            return new JsonResult(Ok(result));
        }

        [HttpPut]
        public async Task<IActionResult> ChangeStatus(Guid NotificationId)
        {
            var result = await _notificationService.ChangeStatus(NotificationId);
            return new JsonResult(Ok(result));

        }

        [HttpPost]
        public async Task<IActionResult> AddDummy()
        {
            string currentUserId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                    ?? _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value;
            //Console.WriteLine(currentUserId);
            //Notification notification = new Notification()
            //{
            //    Content = HotelBookingAPI.Helper.NotificationService.GetNotification("{NOTI02}", "quoc chjt"),
            //    User = 
            //};
            //var result = await _notificationService.Add(notification);
            //return new JsonResult(Ok(result));
            return new JsonResult(Ok(currentUserId));
        }


    }
}
