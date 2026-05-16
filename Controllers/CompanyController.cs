using Domain.DTOs;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]s")]
public class CompanyController
{
    private readonly ICompanyService _companyService;

    public CompanyController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<List<Company>> GetAllCompanyAsync()
    {
        return await _companyService.GetCompaniesAsync();
    }

    [HttpGet("{id}")]
    public async Task<bool> GetByIdAsync(int id)
    {
        return await _companyService.GetCompanyByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> CreateCompanyAsync(Company company)
    {
        return await _companyService.CreateCompanyAsync(company);
    }

    [HttpPut("{id}")]
    public async Task<bool> UpdateCompanyAsync(int id, Company company)
    {
        return await _companyService.UpdateCompanyAsync(id, company);
    }

    [HttpDelete("{id}")]
    public async Task<bool> DeleteCompanyAsync(int id)
    {
        return await _companyService.DeleteCompanyAsync(id);
    }
}