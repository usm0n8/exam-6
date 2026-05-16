using Domain.Dtos.CompanyDto;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/company-controller")]
public class CompanyController
{
    private readonly ICompanyService companyService;

    public CompanyController(ICompanyService companyService)
    {
        this.companyService = companyService;
    }

    [HttpPost]
    public async Task<string> AddCompany(CreateCompanyDto companyDto)
    {
        var result = await companyService.AddCompany(companyDto);

        if (result == 0)
        {
            return "Couldn't create company";
        }

        return "Company created successfully";
    }

    [HttpDelete("{id}")]
    public async Task<string> DeleteCompany(int id)
    {
        var result = await companyService.DeleteCompany(id);

        if (result == false)
        {
            return "Couldn't delete company";
        }

        return "Company deleted successfully";
    }

    [HttpGet]
    public async Task<List<Company>> GetCompanies()
    {
        return await companyService.GetCompanies();
    }

    [HttpGet("{id}")]
    public async Task<Company?> GetCompanyById(int id)
    {
        return await companyService.GetCompanyById(id);
    }

    [HttpPut]
    public async Task<string> UpdateCompany(UpdateCompanyDto companyDto)
    {
        var result = await companyService.UpdateCompany(companyDto);

        if (result == false)
        {
            return "Couldn't update company";
        }

        return "Company updated successfully";
    }
}