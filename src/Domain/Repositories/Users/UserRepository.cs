using LibraryAPI.src.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.src.Domain.Repositories.Users
{
    public class UserRepository : IUserRepository
    {
        private LibraryContext _context;
        public UserRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<Guid> AddUserAsync(User user)
        {
            this._context.Add(user);
            await this._context.SaveChangesAsync();
            return user.Id;
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            var user = await this._context.Users.SingleOrDefaultAsync(x => x.Id == id);

            if (user != null)
            {
                this._context.Users.Remove(user);
                await this._context.SaveChangesAsync();
                return true;
            }
            return false;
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
                .SingleOrDefaultAsync(user => user.Id == id);
        }

        public async Task<bool> UpdateUserAsync(Guid id, User user)
        {
            var u = await this._context.Users.SingleOrDefaultAsync(user => user.Id == id);


            if (u == null) return false;
            u.Name = user.Name;
            u.Email = user.Email;

            await this._context.SaveChangesAsync();
            return true;
        }
    }
}
