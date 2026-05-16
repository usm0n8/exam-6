namespace Domain.Dtos.WorkspaceDto;

public class CreateWorkspaceDto
{
    public int RoomId { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
}
