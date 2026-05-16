using Dapper;
using Domain.Dtos.BookingDto;
using Domain.Entities;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class BookingService(Logger<BookingService> logger, Context context) : IBookingService
{
    public async Task<int> CreateBooking(CreateBookingDto booking)
    {
        logger.LogInformation("Creating booking");

        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to open the database connection");
            throw;
        }

        var checking = "select * from companies where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id = booking.CompanyId });
        if (exists == 0)
        {
            System.Console.WriteLine("Company is not found");
            return 0;
        }

        var checking2 = "select * from workspaces where id = @id";
        var exists2 = await connection.ExecuteAsync(checking2, new { id = booking.WorkspaceId });
        if (exists2 == 0)
        {
            System.Console.WriteLine("Workspace is not found");
            return 0;
        }

        if (booking.BookingDate > DateTime.Now)
        {
            System.Console.WriteLine("Booking date must be greater or equal with now date");
            return 0;
        }

        if (booking.StartTime > booking.EndTime)
        {
            System.Console.WriteLine("Ending time must be greater than starting time");
            return 0;
        }

        var query = $@"insert into booking(company_id, workspace_id, booking_date, start_time, end_time)
                        values(@company_id, @workspace_id, @booking_date, @start_time, @end_time)";

        try
        {
            return await connection.ExecuteAsync(query, booking);
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't create booking");
            throw;
        }

        logger.LogInformation("Created successfully");
    }

    public async Task<Booking?> GetBookingsByDateAsync(DateTime date)
    {
        logger.LogInformation("Getting bookings by date...");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to open the database connection");
            throw;
        }

        var query = "select booking_date from bookings where booking_date = @date";

        try
        {
            return await connection.QueryFirstOrDefaultAsync<Booking>(query, new { date });
        }
        catch (System.Exception)
        {
            logger.LogError("Couldnt get booking date");
            throw;
        }

        logger.LogInformation("Got it successfully");
    }

    public async Task<List<GetCompanyBookingDto>> GetCompanyBookingDto(int id)
    {
        logger.LogInformation("Getting company booking...");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to open the database connection");
            throw;
        }

        var checking = "select * from bookings where company_id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Company is not found");
            return null;
        }

        var query = "select * from bookings where company_id = @id";

        try
        {
            var a = await connection.QueryAsync<GetCompanyBookingDto>(query, new { id });
            return a.ToList();
        }
        catch (System.Exception)
        {
            logger.LogInformation("Couldn't get it");
            throw;
        }
    }

    public async Task<bool> UpdateBookingStatus(int id, string Status)
    {
        logger.LogInformation("Updating booking status...");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to open the database connection");
            throw;
        }

        var checking = "select * from bookings where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Booking is not found");
            return false;
        }

        var query = "update bookings set status = @status";
        try
        {
            await connection.ExecuteAsync(query, new { id, Status });
        }
        catch (System.Exception)
        {
            logger.LogError("couldn't update it");
            throw;
        }

        logger.LogInformation("Updated successfully");
        return true;
    }
}
