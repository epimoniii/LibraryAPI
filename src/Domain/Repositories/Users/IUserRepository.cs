using LibraryAPI.src.Domain.Models;

namespace LibraryAPI.src.Domain.Repositories.Users
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(Guid id);
        Task DeleteUserAsync(Guid id);
        Task<Guid> AddUserAsync(User user);
        Task UpdateUserAsync(Guid id, User user);
    }
}
