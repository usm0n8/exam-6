using Dapper;
using Domain.Dtos.RoomDto;
using Domain.Entities;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class RoomService(Logger<RoomService> logger, Context context) : IRoomService
{
    public async Task<int> CreateRoom(CreateRoomDto room)
    {
        logger.LogInformation("Creating room");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying open database connection");
            throw;
        }

        var checking = "select * from rooms where name = @name";
        var exists = await connection.ExecuteAsync(checking, new { name = room.Name });
        if (exists != 0)
        {
            System.Console.WriteLine("This room already exists");
            return 0;
        }

        if (string.IsNullOrWhiteSpace(room.Name))
        {
            System.Console.WriteLine("Room name is requared");
            return 0;
        }

        if (room.Capacity < 0)
        {
            System.Console.WriteLine("Capacity must be greater than 0");
            return 0;
        }

        if (room.PricePerHour < 0)
        {
            System.Console.WriteLine("Price per hour must be greater than 0");
            return 0;
        }
        var query = $@"insert into rooms(name, capacity, price_per_hour)
                        values(@name, @capacity, @price_per_hour)";

        try
        {
            return await connection.ExecuteAsync(query, room);
            logger.LogInformation("Room is created successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't create a room");
            throw;
        }

    }

    public async Task<bool> DeleteRoom(int id)
    {
        logger.LogInformation("Deleting company");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying open database connection");
            throw;
        }

        var checking = "select * from rooms where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Room is not found");
            return false;
        }

        var query = "delete from rooms where id = @id";

        try
        {
            await connection.ExecuteAsync(query, new { id });
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't delete room");
            throw;
        }

        logger.LogInformation("Room is deleted successfully");
        return true;
    }

    public async Task<Room?> GetRoomById(int id)
    {
        logger.LogInformation("Getting room by id...");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying open database connection");
            throw;
        }

        var checking = "select * from rooms where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Room is not found");
            return null;
        }

        var query = "select * from rooms where id = @id";

        try
        {
            return await connection.QueryFirstOrDefaultAsync<Room>(query, new { id });
            logger.LogInformation("Room got successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't get the room");
            throw;
        }

    }

    public async Task<List<Room>> GetRooms()
    {
        logger.LogInformation("Getting all rooms");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying open database connection");
            throw;
        }

        var query = "select * from rooms";

        try
        {
            var a = await connection.QueryAsync<Room>(query);
            return a.ToList();
            logger.LogInformation("Rooms got successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't get rooms");
            throw;
        }

    }

    public async Task<bool> UpdateRoom(UpdateRoomDto room)
    {
        logger.LogInformation("Updating room");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying open database connection");
            throw;
        }

        var checking = "select * from rooms where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id = room.Id });
        if (exists == 0)
        {
            System.Console.WriteLine("Room is not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(room.Name))
        {
            System.Console.WriteLine("Comapny name is requared");
            return false;
        }

        if (room.Capacity < 0)
        {
            System.Console.WriteLine("Capacity must be greater than 0");
            return false;
        }

        if (room.PricePerHour < 0)
        {
            System.Console.WriteLine("Price per hour must be greater than 0");
            return false;
        }

        var query = "update rooms set name = @name, capacity = @capacity, price_per_hour = @price_per_hour where id = @id";

        try
        {
            await connection.ExecuteAsync(query);
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't update the room");
            throw;
        }

        logger.LogInformation("Updated successfully");
        return true;
    }

}
