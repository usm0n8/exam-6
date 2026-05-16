using Domain.Dtos.WorkspaceDto;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IWorkspaceService
{
    Task<List<WorkSpace>> GetWorkSpaces();
    Task<WorkSpace> GetWorkspaceById(int id);
    Task<int> AddWorkspace(CreateWorkspaceDto workspace);
    Task<bool> UpdateWorkspace(UpdateWorkspaceDto workspace);
    Task<bool> DeleteWorksapce(int id);
}
