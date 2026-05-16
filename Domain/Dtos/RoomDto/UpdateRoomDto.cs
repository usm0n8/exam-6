namespace Domain.Dtos.RoomDto;

public class UpdateRoomDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerHour { get; set; }
}
