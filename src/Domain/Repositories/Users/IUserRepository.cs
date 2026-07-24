using LibraryAPI.src.Domain.Models;

namespace LibraryAPI.src.Domain.Repositories.Users
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(Guid id);
        Task<bool> DeleteUserAsync(Guid id);
        Task<Guid> AddUserAsync(User user);
        Task<bool> UpdateUserAsync(Guid id, User user);
    }
}
