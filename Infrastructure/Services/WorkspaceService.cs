using Dapper;
using Domain.Dtos.WorkspaceDto;
using Domain.Entities;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class WorkspaceService(Logger<WorkspaceService> logger, Context context) : IWorkspaceService
{
    public async Task<int> AddWorkspace(CreateWorkspaceDto workspace)
    {
        logger.LogInformation("Adding new workspace");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to get database connection");
            throw;
        }

        if (string.IsNullOrWhiteSpace(workspace.Name))
        {
            System.Console.WriteLine("Workspace name is requred");
            return 0;
        }

        if (string.IsNullOrWhiteSpace(workspace.Type))
        {
            System.Console.WriteLine("Workspace type is requred");
            return 0;
        }

        var checking = "select * from rooms where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id = workspace.RoomId });
        if (exists == 0)
        {
            System.Console.WriteLine("Room is not found");
            return 0;
        }

        var query = $@"insert into workspaces(room_id, name, type)
                        values(@room_id, @name, @type)";

        try
        {
            return await connection.ExecuteAsync(query, workspace);
            logger.LogInformation("Workspace created successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't create new workspace");
            throw;
        }

    }

    public async Task<bool> DeleteWorksapce(int id)
    {
        logger.LogInformation("Deleting workspace");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to get database connection");
            throw;
        }

        var checking = "select * from workspaces where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Workspace is not found");
            return false;
        }

        var query = "delete from workspaces where id = @id";

        try
        {
            await connection.ExecuteAsync(query, new { id });
            logger.LogInformation("Workspace deleted successfully");
            return true;
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't delete the workspace");
            throw;
        }
    }

    public async Task<WorkSpace?> GetWorkspaceById(int id)
    {
        logger.LogInformation("Getting workspace by id...");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to get database connection");
            throw;
        }

        var checking = "select * from workspaces where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Workspace is not found");
            return null;
        }

        var query = "select * from workspaces where id = @id";

        try
        {
            return await connection.QueryFirstOrDefaultAsync<WorkSpace>(query, new{id});
            logger.LogInformation("Workspace got successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't got the workspace");
            throw;
        }
    }

    public async Task<List<WorkSpace>> GetWorkSpaces()
    {
        logger.LogInformation("Getting all workspaces...");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to get database connection");
            throw;
        }

        var query = "select * from workspaces";
        var a = await connection.QueryAsync<WorkSpace>(query);
        return a.ToList();
        logger.LogInformation("Workspaces got successfully");
    }

    public async Task<bool> UpdateWorkspace(UpdateWorkspaceDto workspace)
    {
        logger.LogInformation("Updating workspace");
        using var connection = context.GetConnection();
        try
        {
            connection.Open();
        }
        catch (System.Exception)
        {
            logger.LogError("An error occured while trying to get database connection");
            throw;
        }

        if (string.IsNullOrWhiteSpace(workspace.Name))
        {
            System.Console.WriteLine("Workspace name is requred");
            return false;
        }

        if (string.IsNullOrWhiteSpace(workspace.Type))
        {
            System.Console.WriteLine("Workspace type is requred");
            return false;
        }

        var checking = "select * from rooms where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id = workspace.RoomId });
        if (exists == 0)
        {
            System.Console.WriteLine("Room is not found");
            return false;
        }

        var checking2 = "select * from workspaces where id = @id";
        var exists2 = await connection.ExecuteAsync(checking2, new{id = workspace.Id});
        if(exists2 == 0)
        {
            System.Console.WriteLine("Workspace is not found");
            return false;
        }

        var query = $@"update workspaces set room_id = @room_id, name = @name, type = @type
                        where id = @id";

        try
        {
            await connection.ExecuteAsync(query, workspace);
            logger.LogInformation("Workspace updated successfully");
            return true;
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't update the workspace");
            throw;
        }
    }

}
