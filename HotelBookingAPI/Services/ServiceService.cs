using AutoMapper;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.Entities;
using HotelBookingAPI.Models.Other;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;

namespace HotelBookingAPI.Services
{
    public class ServiceService(IMapper mapper, IUnitOfWork unitOfWork)
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IGenericRepository<Service> _serviceGenericRepository = unitOfWork.GetRepository<Service>();
        private readonly IGenericRepository<Room> _roomGenericRepository = unitOfWork.GetRepository<Room>();
        private readonly IGenericRepository<Notification> _notificationGenericRepository = unitOfWork.GetRepository<Notification>();
        public async Task<IEnumerable<ServiceDto>> GetAll()
        {
            var result = await _serviceGenericRepository.GetAllAsync();
           
            if (result.Items.IsNullOrEmpty()) return null;
            else
            {
                var serviceDtos = _mapper.Map<IEnumerable<ServiceDto>>(result.Items);
                return serviceDtos;
            }
        }

        public async Task<ServicesInRoomDto> GetServicesByRoomId(Guid roomId)
        {
            var result = await _roomGenericRepository.GetSingleWhereAsync(r => r.Id == roomId);
            var mappedResult = _mapper.Map<ServicesInRoomDto>(result);
            return mappedResult;
        }
        public async Task<bool> Delete(Guid id)
        {
            if (await _serviceGenericRepository.GetByIdAsync(id) != null)
            {
                await _serviceGenericRepository.DeleteAsync(id);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }

        }

        public async Task<bool> Update(UpdateServiceDto serviceDto)
        {
            var result = await _serviceGenericRepository.GetByIdAsync(serviceDto.Id);
            if (result != null)
            {
                _mapper.Map(serviceDto, result);
                await _serviceGenericRepository.UpdateAsync(result);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }

        }

        public async Task<CreateServiceDto> Create(CreateServiceDto service)
        {
            Service newService = new Service()
            {
                Name = service.Name,
                Description = service.Description,
                Price = service.Price,
                IsAvailable = service.IsAvailable,
                ImageUrl = service.ImageUrl,            
            };
            await _serviceGenericRepository.AddAsync(newService);
            await _unitOfWork.SaveChangesAsync();
            return service;
        }

        public async Task<ServiceDto> GetServiceById(Guid serviceId)
        {
            var result = await _serviceGenericRepository.GetByIdAsync(serviceId);
            ServiceDto serviceDto = new ServiceDto();
            var serviceDtos = _mapper.Map(result, serviceDto);
            return serviceDto;
        }

        public async Task<ServiceDetailDto> GetServiceDetailById(Guid serviceId)
        {
            var result = await _serviceGenericRepository.GetByIdAsync(serviceId);
            ServiceDetailDto serviceDto = new ServiceDetailDto();
            var serviceDtos = _mapper.Map(result,serviceDto);
            return serviceDto;
        }

        public async Task<IPagedResult<ServiceDto>> GetPagedAsync(
        int page = 1,
        int size = 10,
        Expression<Func<Service, bool>>? filter = null,
        Func<IQueryable<Service>, IOrderedQueryable<Service>>? orderBy = null)
        {
            var (items, totalCount) = await _serviceGenericRepository.GetPagedAsync(page, size, filter, orderBy);
            var serviceDtos = _mapper.Map<IEnumerable<ServiceDto>>(items);
            return new PagedResult<ServiceDto>(serviceDtos, totalCount, page, size);
        }

        public async Task<bool> UpdateStatus(ServiceStatusDto serviceStatusDto)
        {
            var result = await _serviceGenericRepository.GetByIdAsync(serviceStatusDto.serviceId);
            if (result != null)
            {
                result.IsAvailable = serviceStatusDto.status;
                await _serviceGenericRepository.UpdateAsync(result);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }

        }

        public async Task<bool> AssignServicesToRoom(ServicesRoomDto servicesRoomDto)
        {
            var room = await _roomGenericRepository.GetByIdAsync(servicesRoomDto.RoomId);
            if (room == null)
                return false;

			// Get all services (filter this later if needed)
			var (allServices, _) = await _serviceGenericRepository.GetAllAsync();
			// Remove the services from the room where they are currently assigned
			foreach (var service in allServices)
			{
				// Defensive check in case navigation property isn't loaded
				if (room.Services == null)
					continue;

				var existingService = room.Services.FirstOrDefault(s => s.Id == service.Id);
				if (existingService != null)
				{
					room.Services.Remove(existingService);
					await _roomGenericRepository.UpdateAsync(room);
				}
			}

			// Reassign the services only to the selected rooms
			if (servicesRoomDto.SelectedServiceIds != null && servicesRoomDto.SelectedServiceIds.Any())
			{
				foreach (var serviceId in servicesRoomDto.SelectedServiceIds)
				{
					var service = await _serviceGenericRepository.GetByIdAsync(serviceId);
					if (service != null)
					{
						if (!room.Services.Any(s => s.Id == service.Id))
						{
							room.Services.Add(service);
							await _roomGenericRepository.UpdateAsync(room);
						}
					}
				}
			}

            // Save all changes            
			await _unitOfWork.SaveChangesAsync();            

            return true;
		}

		public async Task<bool> AssignServiceToRoom(ServiceRoomDto serviceRoomDto)
        {
            var service = await _serviceGenericRepository.GetByIdAsync(serviceRoomDto.ServiceId);
            if (service == null)
                return false;

            //Get all rooms (filter this later if needed)
            var (allRooms, _) = await _roomGenericRepository.GetAllAsync();

            // Remove the service from all rooms where it is currently assigned
            foreach (var room in allRooms)
            {
                // Defensive check in case navigation property isn't loaded
                if (room.Services == null)
                    continue;

                var existingService = room.Services.FirstOrDefault(s => s.Id == service.Id);
                if (existingService != null)
                {
                    room.Services.Remove(existingService);
                    await _roomGenericRepository.UpdateAsync(room);
                }
            }

            //Reassign the service only to the selected rooms
            if (serviceRoomDto.SelectedRoomIds != null && serviceRoomDto.SelectedRoomIds.Any())
            {
                foreach (var roomId in serviceRoomDto.SelectedRoomIds)
                {
                    var room = await _roomGenericRepository.GetByIdAsync(roomId);
                    if (room != null)
                    {
                        if (!room.Services.Any(s => s.Id == service.Id))
                        {
                            room.Services.Add(service);
                            await _roomGenericRepository.UpdateAsync(room);
                        }
                    }
                }
            }

            //Save all changes
            await _serviceGenericRepository.UpdateAsync(service);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }


        public async Task<bool> AssignToAllRooms([FromBody] Guid serviceId)
        {

            var service = await _serviceGenericRepository.GetByIdAsync(serviceId);
            if (service == null)
                return false;

            var (allRooms, _) = await _roomGenericRepository.GetAllAsync();
            foreach (var room in allRooms)
            {

                if (!room.Services.Any(s => s.Id == service.Id))
                {
                    room.Services.Add(service);
                    await _roomGenericRepository.UpdateAsync(room);
                }

            }
            await _serviceGenericRepository.UpdateAsync(service);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public IQueryable<UpdateServiceDto> GetAllServicesOdata()
        {
            var (service, _) = _serviceGenericRepository.GetAllAsync().Result;

            var serviceDtos = service.Select(s =>
            {
                var serviceDto = _mapper.Map<UpdateServiceDto>(s);
                return serviceDto;
            });

            return serviceDtos.AsQueryable();
        }

    }
}
