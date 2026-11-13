using Domain.Companies;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Company>> GetAllCompaniesAsync()
        {
            var query = _context.Company.AsNoTracking();

            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Company?> GetCompanyByIdAsync(int id) => await _context.Company.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Company> AddCompanyAsync(Company entity)
        {
            var result = await _context.Company.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Company> UpdateCompanyAsync(Company entity)
        {
            _context.Company.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var entity = await GetCompanyByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Company.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
