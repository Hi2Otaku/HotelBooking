using AutoMapper;
using HotelBookingAPI.Models.DTO;
using HotelBookingAPI.Models.DTO.RoomBooking;
using HotelBookingAPI.Models.DTO.Service;
using HotelBookingAPI.Models.DTO.ServiceBooking;
using HotelBookingAPI.Models.DTO.User;
using HotelBookingAPI.Models.Entities;

namespace HotelBookingAPI.Mappings
{
    public class MappingProfile : Profile
    {
        // Configure object mappings o day
        // Them CreateMap<[From], [To]>.ReverseMap() vao parameterless constructor
        // Dung ReverseMap() de co 2-way mapping

        public MappingProfile()
        {
            CreateMap<User, UserProfileDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UpdateUserDto, User>()
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber));
            CreateMap<User, UpdateEmailConfirmDto>().ReverseMap();
            CreateMap<Room, RoomDto>()
                .ForMember(dest => dest.AverageRating, opt => opt.Ignore())
                .ForMember(dest => dest.TotalReviews, opt => opt.Ignore())
                .ForMember(dest => dest.RoomTypeName, opt => opt.MapFrom(src => src.RoomType!.Description))
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews)); CreateMap<Room, CreateRoomDto>().ReverseMap();


            CreateMap<Room, RoomDto>().ReverseMap();                     
            CreateMap<Room, CreateRoomDto>().ReverseMap();
            CreateMap<Room, UpdateRoomDto>().ReverseMap();
            CreateMap<Room, RoomServiceDetailDto>();
            CreateMap<Room, RoomLiteDto>().ReverseMap();
            CreateMap<Room, RoomOrderDto>().ReverseMap();
            CreateMap<CreateRoomDto, Room>().ReverseMap();
            CreateMap<Review, ReviewResponseDto>().ReverseMap();
            CreateMap<CreateReviewDto, Review>().ReverseMap();
            CreateMap<UpdateReviewDto, Review>().ReverseMap();
            CreateMap<RoomType, RoomTypeDto>();
            CreateMap<CreateRoomTypeDto, RoomType>();
            CreateMap<UpdateRoomTypeDto, RoomType>();
            CreateMap<Room, ServicesInRoomDto>()
                .ForMember(dest => dest.RoomId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Services, opt => opt.MapFrom(src => src.Services));

            CreateMap<Service, UpdateServiceDto>().ReverseMap();
            CreateMap<Service, ServiceDto>().ReverseMap();
            CreateMap<Service, ServiceDetailDto>().ReverseMap();


            CreateMap<RoomBooking, RoomBookingDto>().ReverseMap();
            CreateMap<RoomBooking, ProfileRoomBookingDto>()
                .ForMember(dest => dest.RoomNumber,opt => opt.MapFrom(src => src.Room.RoomNumber))
                .ForMember(dest => dest.Services, opt => opt.MapFrom(src => src.Room.Services))
                .ReverseMap();


            CreateMap<RoomBooking, UpdateRoomBookingDto>().ReverseMap();
            CreateMap<Image, CreateImageDto>().ReverseMap();
            CreateMap<Image, UpdateImageDto>().ReverseMap();
            CreateMap<Image, ImageDto>().ReverseMap();


            // Map from ServiceOrder to OrderServiceDto
            CreateMap<ServiceOrder, OrderServiceDto>()
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => new UserDto
                {
                    UserName = src.User.UserName,
                    LastActive = src.User.LastActive
                }))
                .ForMember(dest => dest.Room, opt => opt.MapFrom(src => new RoomOrderDto
                {
                    RoomNumber = src.RoomBooking.Room.RoomNumber
                }))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));


            // Map from ServiceOrderItem to OrderServiceItemDto
            CreateMap<ServiceOrderItem, OrderServiceItemDto>()
                .ForMember(dest => dest.Service, opt => opt.MapFrom(src => new ServiceDto
                {
                    Id = src.Service.Id,
                    Name = src.Service.Name,
                    Description = src.Service.Description,
                    Price = src.Service.Price,

                    IsAvailable = src.Service.IsAvailable,                  

                }));

            // Optional: reverse mappings if needed
            CreateMap<OrderServiceDto, ServiceOrder>();
            CreateMap<OrderServiceItemDto, ServiceOrderItem>();

        }
    }
}
