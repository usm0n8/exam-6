using Dapper;
using Domain.Dtos.CompanyDto;
using Domain.Entities;
using Infrastructure.DataContext;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class CompanyService(Logger<CompanyService> logger, Context context) : ICompanyService
{
    public async Task<int> AddCompany(CreateCompanyDto companyDto)
    {
        logger.LogInformation("Creating company");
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

        var checking = "select * from companies where name = @name";
        var exists = await connection.ExecuteAsync(checking, new { name = companyDto.Name });
        if (exists != 0)
        {
            System.Console.WriteLine("This company already exists");
            return 0;
        }

        if (string.IsNullOrWhiteSpace(companyDto.Name))
        {
            System.Console.WriteLine("Comapny name is requared");
            return 0;
        }

        if (string.IsNullOrWhiteSpace(companyDto.Phone))
        {
            System.Console.WriteLine("Comapny phone number is requared");
            return 0;
        }

        if (string.IsNullOrWhiteSpace(companyDto.Email))
        {
            System.Console.WriteLine("Comapny email is requared");
            return 0;
        }

        var query = $@"insert into comapnies(name, phone, email)
                        values(@name, @phone, @email)";

        try
        {
            return await connection.ExecuteAsync(query, companyDto);
            logger.LogInformation("Comany created successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't create a comapny");
            throw;
        }

    }

    public async Task<bool> DeleteCompany(int id)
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

        var checking = "select * from comapnies where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Company is not found");
            return false;
        }

        var query = "delete from companies where id = @id";

        try
        {
            await connection.ExecuteAsync(query, new { id });
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't delete comapny");
            throw;
        }

        logger.LogInformation("Comany deleted successfully");
        return true;
    }

    public async Task<List<Company>> GetCompanies()
    {
        logger.LogInformation("Getting all comapnies");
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

        var query = "select * from companies";

        try
        {
            var a = await connection.QueryAsync<Company>(query);
            return a.ToList();
            logger.LogInformation("Companies got successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't get companies");
            throw;
        }

    }

    public async Task<Company?> GetCompanyById(int id)
    {
        logger.LogInformation("Getting company by id...");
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

        var checking = "select * from companies where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Comapny is not found");
            return null;
        }

        var query = "select * from companies where id = @id";

        try
        {
            return await connection.QueryFirstOrDefaultAsync<Company>(query, new { id });
            logger.LogInformation("Comapny got successfully");
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't get the company");
            throw;
        }

    }

    public async Task<bool> UpdateCompany(UpdateCompanyDto companyDto)
    {
        logger.LogInformation("Updating company");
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

        var checking = "select * from companies where id = @id";
        var exists = await connection.ExecuteAsync(checking, new { id = companyDto.Id });
        if (exists == 0)
        {
            System.Console.WriteLine("Company is not found");
            return false;
        }

        if (string.IsNullOrWhiteSpace(companyDto.Name))
        {
            System.Console.WriteLine("Comapny name is requared");
            return false;
        }

        if (string.IsNullOrWhiteSpace(companyDto.Phone))
        {
            System.Console.WriteLine("Comapny phone number is requared");
            return false;
        }

        if (string.IsNullOrWhiteSpace(companyDto.Email))
        {
            System.Console.WriteLine("Comapny email is requared");
            return false;
        }

        var query = "update companies set name = @name, phone = @phone, email = @email where id = @id";

        try
        {
            await connection.ExecuteAsync(query);
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't update the company");
            throw;
        }

        logger.LogInformation("Updated successfully");
        return true;
    }

}
