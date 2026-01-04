using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using HotelBookingAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SampleFE.Models.DTOs;
using SampleFE.Services;

namespace SampleFE.Pages.Admin
{
    public class AddServiceImageModel : PageModel
    {
		private readonly ApiClientService _apiClient;
		private readonly IWebHostEnvironment _webHostEnvironment;
		public IConfiguration Configuration { get; }
		private Cloudinary cloudinary;

		// Giả sử IWebHostEnvironment và DbContext được inject qua constructor
		public AddServiceImageModel(ApiClientService apiClient, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
		{
			_apiClient = apiClient;
			_webHostEnvironment = webHostEnvironment;
			Configuration = configuration;
			cloudinary = new Cloudinary(new Account(
				"dzrpsjtid",
				"825763597552199",
				"gsLEq3IFI_RYWkjm8Dd63g5jPao"
			));
		}

		[BindProperty(SupportsGet = true)]
		public Guid ServiceId { get; set; }

		public ServiceDto? Service { get; set; }		

		[BindProperty]
		public List<IFormFile> NewImages { get; set; }		
		public async Task<IActionResult> OnGetAsync()
		{
			var allService = await _apiClient.GetAllServicesODataAsync($"$filter=Id eq {ServiceId}");

			Service = allService.FirstOrDefault(s => s.Id == ServiceId);            	
			return Page();
		}

		public async Task<IActionResult> OnPostAsync()
		{
			if (NewImages == null || !NewImages.Any())
			{
				// Có thể thêm thông báo lỗi vào TempData
				return RedirectToPage(new { ServiceId = this.ServiceId });
			}

			string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images\\rooms");
			if (!Directory.Exists(uploadsFolder))
			{
				Directory.CreateDirectory(uploadsFolder);
			}

			foreach (var file in NewImages)
			{
				if (file.Length > 0)
				{
					// Gọi service để tải ảnh lên Cloudinary
					var uploadResult = new ImageUploadResult();
					if (file.Length > 0)
					{
						using var stream = file.OpenReadStream();
						var uploadParams = new ImageUploadParams
						{
							File = new FileDescription(file.FileName, stream),
							// Thêm các tùy chọn biến đổi ảnh ở đây nếu muốn
							Transformation = new Transformation().Height(500).Width(500).Crop("fill").Gravity("face")
						};
						uploadResult = await cloudinary.UploadAsync(uploadParams);
					}

					// Kiểm tra xem có lỗi không
					if (uploadResult.Error != null)
					{
						// Xử lý lỗi (ví dụ: log lỗi, hiển thị thông báo)
						// ModelState.AddModelError("", uploadResult.Error.Message);
						// return Page();
						continue; // Bỏ qua file lỗi và tiếp tục với file khác
					}

					// Lấy URL và PublicId từ kết quả trả về
					var imageUrl = uploadResult.SecureUrl.ToString();
					var publicId = uploadResult.PublicId;

                    var allService = await _apiClient.GetAllServicesODataAsync($"$filter=Id eq {ServiceId}");

                    var serviceDto = allService.FirstOrDefault();

					var updateServiceDto = new UpdateServiceDto();
					updateServiceDto.Id = serviceDto.Id;
					updateServiceDto.Name = serviceDto.Name;
					updateServiceDto.Description = serviceDto.Description;
					updateServiceDto.Price = serviceDto.Price;
					updateServiceDto.ImageUrl = imageUrl; // Lưu URL của Cloudinary
					updateServiceDto.IsAvailable = serviceDto.IsAvailable;

					await _apiClient.UpdateServiceAsync(updateServiceDto);

					// ===== LƯU THÔNG TIN ẢNH VÀO DATABASE =====
					// var newImage = new RoomImage 
					// { 
					//     RoomId = this.RoomId, 
					//     ImageUrl = imageUrl,  // Lưu URL của Cloudinary
					//     PublicId = publicId   // Lưu PublicId để sau này có thể xóa
					// };
					// _context.RoomImages.Add(newImage);
					// ===========================================
				}
			}

			// await _context.SaveChangesAsync();
			return RedirectToPage(new { ServiceId = this.ServiceId });
		}

		public async Task<IActionResult> OnPostDeleteAsync(Guid serviceId)
		{
            // ===== TÌM VÀ XÓA ẢNH TRONG DATABASE =====
            // var imageToDelete = await _context.RoomImages.FindAsync(imageId);
            // if (imageToDelete == null) return NotFound();
            // ========================================

            // Xóa file vật lý trên server
            // string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images/rooms", imageToDelete.ImageUrl);
            // if (System.IO.File.Exists(filePath))
            // {
            //     System.IO.File.Delete(filePath);
            // }

            // _context.RoomImages.Remove(imageToDelete);
            // await _context.SaveChangesAsync();

            var allService = await _apiClient.GetAllServicesODataAsync($"$filter=Id eq {serviceId}");

            var serviceDto = allService.FirstOrDefault();

            var updateServiceDto = new UpdateServiceDto();
			updateServiceDto.Id = serviceDto.Id;
			updateServiceDto.Name = serviceDto.Name;
			updateServiceDto.Description = serviceDto.Description;
			updateServiceDto.Price = serviceDto.Price;
			updateServiceDto.ImageUrl = string.Empty; // Lưu URL của Cloudinary
			updateServiceDto.IsAvailable = serviceDto.IsAvailable;
			await _apiClient.UpdateServiceAsync(updateServiceDto);
			return RedirectToPage(new { ServiceId = serviceId });
		}
	}
}
