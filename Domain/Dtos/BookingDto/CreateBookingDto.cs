namespace Domain.Dtos.BookingDto;

public class CreateBookingDto
{
    public int CompanyId { get; set; }
    public int WorkspaceId { get; set; }
    public DateTime BookingDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}