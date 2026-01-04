using HotelBookingMVC.Services;
using Microsoft.AspNetCore.Mvc;
using HotelBookingMVC.ViewModels.Service;


namespace HotelBookingMVC.Controllers
{
    public class ServiceController(ServiceService serviceService, RoomHttpService roomService) : Controller
    {
        private readonly ServiceService _serviceService = serviceService;
        private readonly RoomHttpService _roomService = roomService;

        [HttpGet]
        public async Task<IActionResult> ServiceList(int? page = 1,
                                                    int? pageSize = 10,
                                                    string? query = "",
                                                    string? sortBy = "",
                                                    string? status = "",
                                                    string? order = "")
        {
            var value = await _serviceService.GetPagedService(page, pageSize, query, sortBy, status,order);
            ServiceListVM serviceListVM = new ServiceListVM()
            {
                PagedServices = value
            };
            return View(serviceListVM);
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(Guid serviceId)
        {
            ServiceListVM serviceListVM = new ServiceListVM();
            serviceListVM.Services = await _serviceService.GetAllServices();
            return View(serviceListVM);
        }

        [HttpGet]
        public async Task<IActionResult> ServiceUpdate(Guid serviceId)
        {
            var serviceVM = await _serviceService.GetServiceById(serviceId);
            return View(serviceVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ServiceVM editServiceVM)
        {
            if (!ModelState.IsValid)
            {
                foreach (var entry in ModelState)
                {
                    var key = entry.Key;
                    var errors = entry.Value.Errors;

                    foreach (var error in errors)
                    {
                        Console.WriteLine($"Field: {key}, Error: {error.ErrorMessage}");
                    }
                }
                return RedirectToAction(nameof(ServiceUpdate), new { serviceId = editServiceVM.Id });
            }
            var result = await _serviceService.UpdateService(editServiceVM);
            if (result)
            {
                return RedirectToAction(nameof(ServiceList));
            }
            else return RedirectToAction(nameof(ServiceUpdate), new { serviceId = editServiceVM.Id });


        }

        [HttpGet]
        public IActionResult ServiceAdd()
        {
            ServiceAddVM serviceAddVM = new ServiceAddVM();
            return View(serviceAddVM);
        }

        [HttpPost]
        public async Task<IActionResult> CreateService(ServiceVM serviceAddVM)
        {
            var result = await _serviceService.CreateService(serviceAddVM);
            return RedirectToAction(nameof(ServiceList));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteService(Guid serviceId)
        {

            var result = await _serviceService.DeleteService(serviceId);
            return RedirectToAction(nameof(ServiceList));
        }

        [HttpGet]
        public async Task<IActionResult> ChangeServiceStatus(ServiceStatusVM serviceStatus)
        {
            var result = await _serviceService.UpdateServiceStatus(serviceStatus);
            return RedirectToAction(nameof(ServiceList));
        }

        [HttpGet]
        public async Task<IActionResult> ServiceDetail(Guid serviceId)
        {
            var serviceVM = await _serviceService.GetServiceDetailById(serviceId);
            var rooms = await _roomService.GetRoomsWithCountAsync(1, 100, null, null, "roomnumber", "asc");
            ViewData["AllRooms"] = rooms.Rooms;
            return View(serviceVM);
        }

        [HttpPost]
        public async Task<IActionResult> AssignServicesToRooms(ServiceRoomVM serviceRoomVM)
        {
            var result = await _serviceService.AssignServiceToRoom(serviceRoomVM);
            return RedirectToAction(nameof(ServiceDetail), new { serviceId = serviceRoomVM.ServiceId });
        }

        [HttpGet]
        public async Task<IActionResult> AssignToAllRooms(Guid serviceId)
        {
            var result = await _serviceService.AssignToAllRooms(serviceId);
            return RedirectToAction(nameof(ServiceDetail), new { serviceId });
        }
    }
}
