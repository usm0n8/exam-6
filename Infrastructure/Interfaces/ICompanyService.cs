using Domain.Dtos.CompanyDto;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICompanyService
{
    Task<List<Company>> GetCompanies();
    Task<Company> GetCompanyById(int id);
    Task<int> AddCompany(CreateCompanyDto companyDto);
    Task<bool> UpdateCompany(UpdateCompanyDto companyDto);
    Task<bool> DeleteCompany(int id);
}
