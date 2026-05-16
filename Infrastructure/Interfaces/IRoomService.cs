using Domain.Dtos.RoomDto;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IRoomService
{
    Task<List<Room>> GetRooms();
    Task<Room> GetRoomById(int id);
    Task<int> CreateRoom(CreateRoomDto room);
    Task<bool> UpdateRoom(UpdateRoomDto room);
    Task<bool> DeleteRoom(int id);
}
