using AutoMapper;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.Entities;

namespace HotelBookingAPI.Services
{
    public class ImageService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IGenericRepository<Image> _imageRepository = unitOfWork.GetRepository<Image>();
        private readonly IMapper _mapper = mapper;
        public async Task<Image?> GetByIdAsync(Guid imageId)
        {
            return await _imageRepository.GetByIdAsync(imageId);
        }
        public async Task<(IEnumerable<Image> Items, int TotalCount)> GetAllImagesAsync()
        {
            return await _imageRepository.GetAllAsync();
        }
        public async Task<int> CreateImageAsync(CreateImageDto dto)
        {
            var image = _mapper.Map<Image>(dto);
            await _imageRepository.AddAsync(image);
            return await _unitOfWork.SaveChangesAsync();
        }
        public async Task<int> UpdateImageAsync(Guid imageId, UpdateImageDto dto)
        {
            var image = await _imageRepository.GetByIdAsync(imageId)
                ?? throw new KeyNotFoundException("Could not find requested image.");

            _mapper.Map(dto, image);
            return await _unitOfWork.SaveChangesAsync();
        }
        public async Task<int> DeleteImageAsync(Guid imageId)
        {
            await _imageRepository.DeleteAsync(imageId); 
            return await _unitOfWork.SaveChangesAsync();
        }
        public async Task<int> DeleteImagesByRoomIdAsync(Guid roomId)
        {
            var images = await _imageRepository.GetAllWhereAsync(i => i.RoomId == roomId);
            if (images.Count == 0)
            {
                throw new KeyNotFoundException("No images found for the specified room.");
            }

            await _imageRepository.DeleteRangeAsync(images);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> DeleteImagesByServiceIdAsync(Guid serviceId)
        {
            var images = await _imageRepository.GetAllWhereAsync(i => i.ServiceId == serviceId);
            if (images.Count == 0)
            {
                throw new KeyNotFoundException("No images found for the specified service.");
            }

            await _imageRepository.DeleteRangeAsync(images);
            return await _unitOfWork.SaveChangesAsync();
        }

        public IQueryable<ImageDto> GetAllImagesOdata()
        {
            var (image, _) = _imageRepository.GetAllAsync().Result;

            var imageDto = image.Select(i =>
            {
                var imageDto = _mapper.Map<ImageDto>(i);
                return imageDto;
            });

            return imageDto.AsQueryable();
        }
        public async Task<IEnumerable<Image>> GetImagesByRoomIdAsync(Guid roomId)
        {
            return await _imageRepository.GetAllWhereAsync(i => i.RoomId == roomId);
        }
        public async Task<int> CountImagesByRoomIdAsync(Guid roomId)
        {
            var images = await _imageRepository.GetAllWhereAsync(i => i.RoomId == roomId);
            return images.Count;
        }

    }
}