using CloudinaryDotNet;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelBookingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ImageController : Controller
    {
        private readonly ImageService _imageService;

        public ImageController(ImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var images = await _imageService.GetAllImagesAsync();            
            return Ok(images.Items);
        }

        [HttpGet("{imageId}")]
        public async Task<IActionResult> GetById(Guid imageId)
        {
            var image = await _imageService.GetByIdAsync(imageId);
            if (image == null)
            {
                return NotFound();
            }
            return Ok(image);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateImageDto createImageDto)
        {
            if (createImageDto == null)
            {
                return BadRequest("Invalid image data.");
            }

            var createdImage = await _imageService.CreateImageAsync(createImageDto);
            return Ok(new { Message = "Image created successfully.", ImageId = createdImage });
        }
        [HttpPut("{imageId}")]
        public async Task<IActionResult> Update(Guid imageId, [FromBody] UpdateImageDto updateImageDto)
        {
            if (updateImageDto == null)
            {
                return BadRequest("Invalid image data.");
            }

            var updatedCount = await _imageService.UpdateImageAsync(imageId, updateImageDto);
            if (updatedCount == 0)
            {
                return NotFound("Image not found.");
            }
            return Ok(new { Message = "Image updated successfully." });
        }
        [HttpDelete("{imageId}")]
        public async Task<IActionResult> Delete(Guid imageId)
        {
            var deletedCount = await _imageService.DeleteImageAsync(imageId);
            if (deletedCount == 0)
            {
                return NotFound("Image not found.");
            }
            return Ok(new { Message = "Image deleted successfully." });
        }
        [HttpDelete("DeleteByRoomId/{roomId}")]
        public async Task<IActionResult> DeleteByRoomId(Guid roomId)
        {
            var deletedCount = await _imageService.DeleteImagesByRoomIdAsync(roomId);
            if (deletedCount == 0)
            {
                return NotFound("No images found for the specified room.");
            }
            return Ok(new { Message = "Images deleted successfully." });
        }
        [HttpDelete("DeleteByServiceId/{serviceId}")]
        public async Task<IActionResult> DeleteByServiceId(Guid serviceId)
        {
            var deletedCount = await _imageService.DeleteImagesByServiceIdAsync(serviceId);
            if (deletedCount == 0)
            {
                return NotFound("No images found for the specified service.");
            }
            return Ok(new { Message = "Images deleted successfully." });
        }
        [HttpGet("odata/Image")]
        public IActionResult GetAllImagesOdata()
        {
            var query = _imageService.GetAllImagesOdata();
            return Ok(query);
        }
        [HttpGet("{roomId}")]
        public async Task<IActionResult> GetImagesByRoomId(Guid roomId)
        {
            var images = await _imageService.GetImagesByRoomIdAsync(roomId);

            var imageDto = images.Select(i => new ImageDto
            {
                Id = i.Id,
                ImageUrl = i.ImageUrl,
                RoomId = i.RoomId,
                ServiceId = i.ServiceId
            });

            return Ok(imageDto);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllMB()
        {
            var (images, totalCount) = await _imageService.GetAllImagesAsync();
            return Ok(new { data = images, total = totalCount });
        }

        [HttpGet("{roomId}")]
        public async Task<IActionResult> CountImagesByRoomId(Guid roomId)
        {
            var count = await _imageService.CountImagesByRoomIdAsync(roomId);
            return Ok(new { ImageCount = count });
        }

    }
}