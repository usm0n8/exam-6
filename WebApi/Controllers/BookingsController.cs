using Domain.Dtos.BookingDto;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/booking-controller")]
public class BookingController
{
    private readonly IBookingService bookingService;

    public BookingController(IBookingService bookingService)
    {
        this.bookingService = bookingService;
    }

    [HttpPost]
    public async Task<string> CreateBooking(CreateBookingDto booking)
    {
        var result = await bookingService.CreateBooking(booking);

        if (result == 0)
        {
            return "Couldn't create booking";
        }

        return "Booking created successfully";
    }

    [HttpGet("by-date")]
    public async Task<Booking?> GetBookingsByDateAsync(DateTime date)
    {
        return await bookingService.GetBookingsByDateAsync(date);
    }

    [HttpGet("company/{id}")]
    public async Task<List<GetCompanyBookingDto>> GetCompanyBookingDto(int id)
    {
        return await bookingService.GetCompanyBookingDto(id);
    }

    [HttpPut("{id}")]
    public async Task<string> UpdateBookingStatus(int id, string status)
    {
        var result = await bookingService.UpdateBookingStatus(id, status);

        if (result == false)
        {
            return "Couldn't update booking status";
        }

        return "Booking status updated successfully";
    }
}