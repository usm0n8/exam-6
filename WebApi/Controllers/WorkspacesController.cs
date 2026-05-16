using Domain.Dtos.WorkspaceDto;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/workspace-controller")]
public class WorkspaceController
{
    private readonly IWorkspaceService workspaceService;

    public WorkspaceController(IWorkspaceService workspaceService)
    {
        this.workspaceService = workspaceService;
    }

    [HttpPost]
    public async Task<string> AddWorkspace(CreateWorkspaceDto workspace)
    {
        var result = await workspaceService.AddWorkspace(workspace);

        if (result == 0)
        {
            return "Couldn't create workspace";
        }

        return "Workspace created successfully";
    }

    [HttpDelete("{id}")]
    public async Task<string> DeleteWorksapce(int id)
    {
        var result = await workspaceService.DeleteWorksapce(id);

        if (result == false)
        {
            return "Couldn't delete workspace";
        }

        return "Workspace deleted successfully";
    }

    [HttpGet]
    public async Task<List<WorkSpace>> GetWorkSpaces()
    {
        return await workspaceService.GetWorkSpaces();
    }

    [HttpGet("{id}")]
    public async Task<WorkSpace?> GetWorkspaceById(int id)
    {
        return await workspaceService.GetWorkspaceById(id);
    }

    [HttpPut]
    public async Task<string> UpdateWorkspace(UpdateWorkspaceDto workspace)
    {
        var result = await workspaceService.UpdateWorkspace(workspace);

        if (result == false)
        {
            return "Couldn't update workspace";
        }

        return "Workspace updated successfully";
    }
}