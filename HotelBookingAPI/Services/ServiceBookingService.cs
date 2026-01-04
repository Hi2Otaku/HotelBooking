using AutoMapper;
using HotelBookingAPI.Extensions;
using HotelBookingAPI.Interfaces;
using HotelBookingAPI.Models.DTO;

using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingAPI.Models.DTO.StaffDto;
using HotelBookingAPI.Models.DTO.User;
using HotelBookingAPI.Models.Entities;
using Microsoft.AspNetCore.SignalR;
using VNPAY.NET;

namespace HotelBookingAPI.Services
{
    public class ServiceBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<ServiceOrder> _serviceOrderGenericRepository;
        private readonly IGenericRepository<ServiceOrderItem> _serviceOrderItemGenericRepository;
        private readonly IGenericRepository<RoomBooking> _roomBookingGenericRepository;
        private readonly IGenericRepository<Service> _serviceGenericRepository;
        private readonly IGenericRepository<User> _userGenericRepository;
        private readonly IHubContext<ServiceOrderHub> _hubContext;
        private readonly VnpayService _vnpayService;
        private readonly IConfiguration _configuration;
        private readonly IVnpay _vnPay;
        private const string callbackUrl = "https://localhost:7019/api/ServiceBooking/Callback";

        public ServiceBookingService(IUnitOfWork unitOfWork, IMapper mapper, IHubContext<ServiceOrderHub> hubContext, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _hubContext = hubContext;
            _serviceGenericRepository = unitOfWork.GetRepository<Service>();
            _serviceOrderGenericRepository = unitOfWork.GetRepository<ServiceOrder>();
            _roomBookingGenericRepository = unitOfWork.GetRepository<RoomBooking>();
            _userGenericRepository = unitOfWork.GetRepository<User>();
            _serviceOrderItemGenericRepository = unitOfWork.GetRepository<ServiceOrderItem>();
            _configuration = configuration;
            _vnPay = new Vnpay();
            _vnpayService = new VnpayService(_vnPay, _configuration, callbackUrl);
        }

        public async Task<int> OrderService(OrderServiceCreateDto order, Guid userId)
        {
            var serviceOrderItems = new List<ServiceOrderItem>();

            foreach (var serviceId in order.ServiceIds)
            {
                var service = await _serviceGenericRepository.GetByIdAsync(serviceId);
                if (service == null)
                    throw new Exception($"Service not found: {serviceId}");

                serviceOrderItems.Add(new ServiceOrderItem
                {
                    ServiceId = serviceId,
                    UnitPrice = service.Price
                });
            }

            var serviceOrder = new ServiceOrder
            {
                UserId = userId,
                RoomBookingId = order.RoomBookingId,
                TotalPrice = serviceOrderItems.Sum(i => i.UnitPrice),
                Items = serviceOrderItems,
                User = _userGenericRepository.GetAllWhereAsync(x => x.Id == userId).Result.FirstOrDefault(),
                RoomBooking = _roomBookingGenericRepository.GetAllWhereAsync(x => x.Id == order.RoomBookingId).Result.FirstOrDefault()
            };
            await _serviceOrderGenericRepository.AddAsync(serviceOrder);            

            try
            {
                var result = _mapper.Map<OrderServiceDto>(serviceOrder);
                var roomBooking = await _roomBookingGenericRepository.GetByIdAsync(order.RoomBookingId);
                var user = await _userGenericRepository.GetByIdAsync(userId);
                var mappedRoom = _mapper.Map<RoomOrderDto>(roomBooking.Room);
                result.Room = mappedRoom;
                result.User = _mapper.Map<UserDto>(user);
                await _hubContext.Clients.All.SendAsync("ReceiveNewServiceOrder", result);                

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to send message: {ex.Message}");
            }
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<StaffOrderServiceDto>> GetOrdersForStaff()
        {
            var result = await _serviceOrderGenericRepository.GetAllAsync();
            var dtos = _mapper.Map<IEnumerable<StaffOrderServiceDto>>(result.Items);
            return dtos;
        }
        public async Task<IEnumerable<OrderServiceDto>> GetAllOrders()
        {
            var result = await _serviceOrderGenericRepository.GetAllAsync();            
            var dtos = _mapper.Map<IEnumerable<OrderServiceDto>>(result.Items);
            return dtos;
        }
        public async Task<IEnumerable<OrderServiceDto>> GetAllOrdersByRoomBookingId(Guid id)
        {
            var result = await _serviceOrderGenericRepository.GetAllWhereAsync(r => r.RoomBookingId == id);
            var dtos = _mapper.Map<IEnumerable<OrderServiceDto>>(result);
            return dtos;
        }

        public async Task<bool> ApproveOrders(OrderApproveDto orders)
        {
            var result = await _serviceOrderGenericRepository.GetByIdAsync(orders.orderId);
            var orderItem = result.Items.Where(r => r.Id == orders.orderItemId).FirstOrDefault().IsApproved = orders.isApproved;
            await _serviceOrderGenericRepository.UpdateAsync(result);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<OrderServiceItemDto>> GetAllOrdersByUserId(Guid userId)
        {
            var result = await _serviceOrderGenericRepository.GetAllWhereAsync(r => r.UserId == userId);
            var dtos = _mapper.Map<IEnumerable<OrderServiceDto>>(result);
            List<OrderServiceItemDto> allItems = dtos.SelectMany(order => order.Items).ToList();
            return allItems;
        }

        public async Task<bool> HandlePaymentResultAsync(IQueryCollection query)
        {
            var result = _vnpayService.GetPaymentResult(query);

            if (!result.IsSuccess) return false;

            // xu ly thanh toan thanh cong

            return true;
        }
    }
}
