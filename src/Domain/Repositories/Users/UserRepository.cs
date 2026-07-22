using LibraryAPI.src.Domain.Models;
using System.Data.Entity;

namespace LibraryAPI.src.Domain.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private LibraryContext _context;
        public UserRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task AddUserAsync(User user)
        {
            this._context.Add(user);
            await this._context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await this._context.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (user != null)
            {
                this._context.Users.Remove(user);
                await this._context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await this._context.Users
                .Include(user => user.Loans)
                .ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await this._context.Users
                .Include(user => user.Loans)
                .FirstOrDefaultAsync(user => user.Id == id);
        }
    }
}
