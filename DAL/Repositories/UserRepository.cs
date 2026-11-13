using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsersAsync() => await _context.User.AsNoTracking().OrderBy(x => x.Email).ToListAsync();

        public async Task<User?> GetUserByIdAsync(int id) => await _context.User.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<User?> GetUserByEmailAsync(string email) => await _context.User.FirstOrDefaultAsync(x => x.Email == email);

        public async Task<bool> ExistsByEmailAsync(string email, int? exceptId = null) =>
            await _context.User.AnyAsync(x => x.Email == email && (exceptId == null || x.Id != exceptId));

        public async Task<User> AddUserAsync(User user)
        {
            var result = await _context.User.AddAsync(user);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            _context.User.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
