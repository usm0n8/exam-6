namespace Domain.Dtos.WorkspaceDto;

public class UpdateWorkspaceDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
}
