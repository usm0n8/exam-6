using Domain.Dtos.RoomDto;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/room-controller")]
public class RoomController
{
    private readonly IRoomService roomService;

    public RoomController(IRoomService roomService)
    {
        this.roomService = roomService;
    }

    [HttpPost]
    public async Task<string> CreateRoom(CreateRoomDto room)
    {
        var result = await roomService.CreateRoom(room);

        if (result == 0)
        {
            return "Couldn't create room";
        }

        return "Room created successfully";
    }

    [HttpDelete("{id}")]
    public async Task<string> DeleteRoom(int id)
    {
        var result = await roomService.DeleteRoom(id);

        if (result == false)
        {
            return "Couldn't delete room";
        }

        return "Room deleted successfully";
    }

    [HttpGet]
    public async Task<List<Room>> GetRooms()
    {
        return await roomService.GetRooms();
    }

    [HttpGet("{id}")]
    public async Task<Room?> GetRoomById(int id)
    {
        return await roomService.GetRoomById(id);
    }

    [HttpPut]
    public async Task<string> UpdateRoom(UpdateRoomDto room)
    {
        var result = await roomService.UpdateRoom(room);

        if (result == false)
        {
            return "Couldn't update room";
        }

        return "Room updated successfully";
    }
}