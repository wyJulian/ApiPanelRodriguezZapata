namespace Domain.Companies
{
    public interface ICompanyRepository
    {
        Task<List<Company>> GetAllCompaniesAsync();
        Task<Company?> GetCompanyByIdAsync(int id);
        Task<Company> AddCompanyAsync(Company entity);
        Task<Company> UpdateCompanyAsync(Company entity);
        Task<bool> DeleteCompanyAsync(int id);

    }
}
