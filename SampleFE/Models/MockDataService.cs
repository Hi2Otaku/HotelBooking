using SampleFE.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SampleFE.Models;

public class MockDataService
{
    public readonly List<User> Users;
    public readonly List<Room> Rooms;
    public readonly List<RoomType> RoomTypes;
    public readonly List<RoomBooking> RoomBookings;
    public readonly List<Service> Services;
    public readonly List<Review> Reviews;

    private readonly List<ServiceBooking> _roomServiceAssignments;

    public MockDataService()
    {
        Users = new List<User>
        {
            new User { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), UserName = "Alice", Email = "alice@example.com", LastActive = DateTime.Now.AddDays(-2) },
            new User { Id = Guid.Parse("a1b2c3d4-e5f6-7890-1234-567890abcdef"), UserName = "Admin", Email = "admin@hotel.com", LastActive = DateTime.Now }
        };

        RoomTypes = new List<RoomType>
        {
            new RoomType { Id = Guid.NewGuid(), Description = "Suite" },
            new RoomType { Id = Guid.NewGuid(), Description = "Deluxe" }
        };

        Rooms = new List<Room>
        {
            new Room { Id = Guid.NewGuid(), RoomId = "K101", RoomNumber = "101", Capacity = 2, PricePerNight = 350, IsAvailable = true, Description = "A luxurious suite with ocean views.", RoomTypeId = RoomTypes[0].Id, RoomType = RoomTypes[0] },
            new Room { Id = Guid.NewGuid(), RoomId = "D205", RoomNumber = "205", Capacity = 2, PricePerNight = 220, IsAvailable = false, Description = "A deluxe room with garden access.", RoomTypeId = RoomTypes[1].Id, RoomType = RoomTypes[1] }
        };

        RoomBookings = new List<RoomBooking>
        {
            new RoomBooking { Id = Guid.NewGuid(), UserId = Users[0].Id, RoomId = Rooms[0].Id, CheckInDate = DateTime.Now.AddDays(10), CheckOutDate = DateTime.Now.AddDays(15), TotalPrice = 1750, BookingStatus = BookingStatus.Confirmed, CreatedAt = DateTime.Now.AddDays(-1) },
            new RoomBooking { Id = Guid.NewGuid(), UserId = Users[1].Id, RoomId = Rooms[1].Id, CheckInDate = DateTime.Now.AddDays(1), CheckOutDate = DateTime.Now.AddDays(3), TotalPrice = 440, BookingStatus = BookingStatus.Confirmed, CreatedAt = DateTime.Now }

        };

        Services = new List<Service>
        {
            new Service { Id = Guid.NewGuid(), Name = "Airport Transfer", Description = "Private transfer to and from the airport.", Price = 75.00m, IsAvailable = true, CreatedAt = DateTime.Now },
            new Service { Id = Guid.NewGuid(), Name = "Spa Package", Description = "A full day of relaxation at our world-class spa.", Price = 250.00m, IsAvailable = true, CreatedAt = DateTime.Now },
            new Service { Id = Guid.NewGuid(), Name = "In-Room Dining", Description = "Enjoy delicious meals from the comfort of your room.", Price = 0m, IsAvailable = true, CreatedAt = DateTime.Now }
        };

        Reviews = new List<Review>
        {
            new Review { Id = Guid.NewGuid(), RoomId = Rooms[0].Id, UserId = Users[0].Id, Rating = 5, Content = "Absolutely stunning view and wonderful service. Worth every penny!", CreatedAt = DateTime.Now.AddDays(-5) },
            new Review { Id = Guid.NewGuid(), RoomId = Rooms[1].Id, UserId = Users[1].Id, Rating = 4, Content = "The room was clean and comfortable. A very peaceful stay.", CreatedAt = DateTime.Now.AddDays(-10) }
        };

        _roomServiceAssignments = new List<ServiceBooking>
        {
            // Assign 3 services to Room 1
            new ServiceBooking { RoomId = Rooms[0].Id, ServiceId = Services[0].Id },
            new ServiceBooking { RoomId = Rooms[0].Id, ServiceId = Services[1].Id },
            new ServiceBooking { RoomId = Rooms[0].Id, ServiceId = Services[2].Id },
            // Assign 1 service to Room 2
            new ServiceBooking { RoomId = Rooms[1].Id, ServiceId = Services[0].Id },
        };
    }

    public List<User> GetAllUsers() => Users;
    public User GetUserById(Guid id) => Users.FirstOrDefault(u => u.Id == id);
    public List<Room> GetAllRooms() => Rooms;
    public Room GetRoomById(Guid id) => Rooms.FirstOrDefault(r => r.Id == id);
    public List<Review> GetReviewsByRoomId(Guid roomId) => Reviews.Where(r => r.RoomId == roomId).OrderByDescending(r => r.CreatedAt).ToList();
    public List<RoomBooking> GetAllBookings() => RoomBookings;
    public RoomBooking GetBookingById(Guid id) => RoomBookings.FirstOrDefault(b => b.Id == id);
    public List<RoomType> GetAllRoomTypes() => RoomTypes;
    public Service GetServiceById(Guid id) => Services.FirstOrDefault(s => s.Id == id);
    public List<Service> GetAllServices() => Services;
    public bool HasUserBookedRoom(Guid userId, Guid roomId)
    {
        // Check if there's any booking (past, present, or future) for this user and room.
        return RoomBookings.Any(b =>
            b.UserId == userId &&
            b.RoomId == roomId);
    }
    public List<Service> GetServicesForRoom(Guid roomId)
    {
        var serviceIds = _roomServiceAssignments
            .Where(rs => rs.RoomId == roomId)
            .Select(rs => rs.ServiceId)
            .ToList();

        return Services.Where(s => serviceIds.Contains(s.Id)).ToList();
    }
    public void UpdateServicesForRoom(Guid roomId, List<Guid> newServiceIds, Guid adminUserId)
    {
        // Remove old assignments for this room
        _roomServiceAssignments.RemoveAll(rs => rs.RoomId == roomId);

        // Add the new assignments
        foreach (var serviceId in newServiceIds)
        {
            _roomServiceAssignments.Add(new ServiceBooking
            {
                Id = Guid.NewGuid(),
                RoomId = roomId,
                ServiceId = serviceId,
                UserId = adminUserId, // Track which admin made the change
                BookingDate = DateTime.Now,
                BookingStatus = BookingStatus.Confirmed // Using a default status
            });
        }
    }
    public bool IsRoomAvailableForDates(Guid roomId, DateTime checkIn, DateTime checkOut)
	{
		var bookingsForRoom = RoomBookings.Where(b => b.RoomId == roomId && b.BookingStatus != BookingStatus.Cancelled);

		// A conflict exists if the new booking starts before an existing one ends,
		// AND the new booking ends after that existing one starts.
		foreach (var existingBooking in bookingsForRoom)
		{
			if (checkIn < existingBooking.CheckOutDate && checkOut > existingBooking.CheckInDate)
			{
				return false; // Conflict found
			}
		}
		return true; // No conflicts
	}
	public void AddReview(Review review)
    {
        review.Id = Guid.NewGuid();
        review.CreatedAt = DateTime.Now;
        Reviews.Add(review);
    }
    // Method to add a new room
    public void AddRoom(Room room)
    {
        // In a real app, this would be an insert to the database.
        // Here, we just add to the in-memory list.
        room.Id = Guid.NewGuid();
        room.CreatedAt = DateTime.Now;
        // Find the matching RoomType object to ensure navigation properties are set
        room.RoomType = GetRoomById(room.RoomTypeId)?.RoomType;
        Rooms.Add(room);
    }
    public void AddService(Service service)
    {
        service.Id = Guid.NewGuid();
        service.CreatedAt = DateTime.Now;
        Services.Add(service);
    }
    public void UpdateRoom(Room roomToUpdate)
    {
        var existingRoom = GetRoomById(roomToUpdate.Id);
        if (existingRoom != null)
        {
            existingRoom.RoomNumber = roomToUpdate.RoomNumber;
            existingRoom.RoomId = roomToUpdate.RoomNumber;
            existingRoom.RoomTypeId = roomToUpdate.RoomTypeId;
            existingRoom.RoomType = GetAllRoomTypes().FirstOrDefault(rt => rt.Id == roomToUpdate.RoomTypeId);
            existingRoom.Capacity = roomToUpdate.Capacity;
            existingRoom.PricePerNight = roomToUpdate.PricePerNight;
            existingRoom.Description = roomToUpdate.Description;
            existingRoom.IsAvailable = roomToUpdate.IsAvailable;
            existingRoom.LastModifiedAt = DateTime.Now;
        }
    }

    public void UpdateService(Service serviceToUpdate)
    {
        var existingService = GetServiceById(serviceToUpdate.Id);
        if (existingService != null)
        {
            existingService.Name = serviceToUpdate.Name;
            existingService.Description = serviceToUpdate.Description;
            existingService.Price = serviceToUpdate.Price;
            existingService.IsAvailable = serviceToUpdate.IsAvailable;
            existingService.LastModifiedAt = DateTime.Now;
        }
    }
    public Guid AddBooking(RoomBooking booking)
    {
        booking.Id = Guid.NewGuid();
        booking.CreatedAt = DateTime.Now;

        // Simulate booking logic
        var room = GetRoomById(booking.RoomId);        

        RoomBookings.Add(booking);
        return booking.Id;
    }

    public void UpdateBookingStatus(Guid bookingId, BookingStatus newStatus)
    {
        var booking = GetBookingById(bookingId);
        if (booking != null)
        {
            booking.BookingStatus = newStatus;

        }
    }
}