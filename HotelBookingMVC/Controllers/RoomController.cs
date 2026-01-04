using HotelBookingAPI.Models.Entities;
using HotelBookingMVC.Services;
using HotelBookingMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace HotelBookingMVC.Controllers
{
    public class RoomController(RoomHttpService roomService) : Controller
    {
        private readonly RoomHttpService _roomService = roomService;

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(Guid id)
        {
            ViewBag.RoomId = id;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetRooms(
            int page = 1, int pageSize = 10, string? filterBy = null,
            string? searchTerm = null, string sortBy = "roomnumber", string sortOrder = "asc")
        {
            var roomData = await _roomService.GetRoomsWithCountAsync(page, pageSize, filterBy, searchTerm, sortBy, sortOrder);

            page = Math.Max(1, page);
            var totalPages = roomData.TotalCount == 0 ? 1 : (int)Math.Ceiling((double)roomData.TotalCount / pageSize);
            var currentPage = Math.Min(page, totalPages);
            var startItem = roomData.TotalCount == 0 ? 0 : ((currentPage - 1) * pageSize) + 1;
            var endItem = Math.Min(currentPage * pageSize, roomData.TotalCount);

            if (roomData.Rooms.Count < pageSize && currentPage == totalPages)
            {
                endItem = startItem + roomData.Rooms.Count - 1;
                if (roomData.Rooms.Count == 0) startItem = 0;
            }

            return Ok(new
            {
                rooms = roomData.Rooms,
                totalCount = roomData.TotalCount,
                currentPage = currentPage,
                totalPages = totalPages,
                pageSize = pageSize,
                hasPreviousPage = currentPage > 1,
                hasNextPage = currentPage < totalPages,
                startItem = startItem,
                endItem = endItem
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetRoomDetails(Guid id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            return room == null ? NotFound() : Ok(room);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var roomTypes = await _roomService.GetRoomTypesAsync();

            var data = new RoomAddVM
            {
                RoomTypes = roomTypes.OrderBy(rt => rt.Description).Select(rt => new SelectListItem
                {
                    Text = rt.Description,
                    Value = rt.Id.ToString()
                }).ToList()
            };

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoomAddVM createRoomVM)
        {
            TempData.Remove("successMessage");
            TempData.Remove("errorMessage");

            if (!ModelState.IsValid)
            {
                var roomTypes = await _roomService.GetRoomTypesAsync();
                createRoomVM.RoomTypes = roomTypes.OrderBy(rt => rt.Description).Select(rt => new SelectListItem
                {
                    Text = rt.Description,
                    Value = rt.Id.ToString()
                }).ToList();
                return View(createRoomVM);
            }

            try
            {
                await _roomService.CreateRoomAsync(createRoomVM);
                TempData["successMessage"] = "Room created successfully.";

                // Reset form data để tạo room mới
                var roomTypes = await _roomService.GetRoomTypesAsync();
                var newCreateVM = new RoomAddVM
                {
                    RoomTypes = roomTypes.OrderBy(rt => rt.Description).Select(rt => new SelectListItem
                    {
                        Text = rt.Description,
                        Value = rt.Id.ToString()
                    }).ToList()
                };

                // Ở lại trang Create thay vì redirect về Index
                return View(newCreateVM);
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = $"Failed to create room. Error: {ex.Message}";
                var roomTypes = await _roomService.GetRoomTypesAsync();
                createRoomVM.RoomTypes = roomTypes.OrderBy(rt => rt.Description).Select(rt => new SelectListItem
                {
                    Text = rt.Description,
                    Value = rt.Id.ToString()
                }).ToList();
                return View(createRoomVM);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            var roomTypes = await _roomService.GetRoomTypesAsync();

            var editVM = new RoomEditVM
            {
                Id = room.Id,
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                Capacity = room.Capacity,
                PricePerNight = room.PricePerNight,
                Description = room.Description,
                IsAvailable = room.IsAvailable,
                RoomTypeId = room.RoomTypeId,
                RoomTypes = roomTypes.OrderBy(rt => rt.Description).Select(rt => new SelectListItem
                {
                    Text = rt.Description,
                    Value = rt.Id.ToString()
                }).ToList()
            };

            return View(editVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(RoomEditVM editRoomVM)
        {
            if (!ModelState.IsValid)
            {
                var roomTypes = await _roomService.GetRoomTypesAsync();
                editRoomVM.RoomTypes = roomTypes.OrderBy(rt => rt.Description).Select(rt => new SelectListItem
                {
                    Text = rt.Description,
                    Value = rt.Id.ToString()
                }).ToList();
                return View(editRoomVM);
            }

            try
            {
                await _roomService.UpdateRoomAsync(editRoomVM.Id, editRoomVM);
                TempData["successMessage"] = "Room updated successfully.";
                return RedirectToAction(nameof(Edit), new { id = editRoomVM.Id });
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = $"Failed to update room. Error: {ex.Message}";
                var roomTypes = await _roomService.GetRoomTypesAsync();
                editRoomVM.RoomTypes = roomTypes.OrderBy(rt => rt.Description).Select(rt => new SelectListItem
                {
                    Text = rt.Description,
                    Value = rt.Id.ToString()
                }).ToList();
                return View(editRoomVM);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _roomService.DeleteRoomAsync(id);
                TempData["successMessage"] = "Room deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = $"Failed to delete room. Error: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAvailability(Guid roomId, bool isAvailable)
        {
            try
            {
                await _roomService.UpdateRoomAvailabilityAsync(roomId, isAvailable);
                return Ok(new { success = true, message = "Room availability updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = $"Failed to update availability. Error: {ex.Message}" });
            }
        }
    }
}