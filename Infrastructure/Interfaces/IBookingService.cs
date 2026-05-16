using Domain.Dtos.BookingDto;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IBookingService
{
    Task<List<GetCompanyBookingDto>> GetCompanyBookingDto(int id);
    Task<int> CreateBooking(CreateBookingDto booking);
    Task<bool> UpdateBookingStatus(int id, string Status);
    Task<Booking> GetBookingsByDateAsync(DateTime date);
}
