using LibraryAPI.src.Api.Dto;

namespace LibraryAPI.src.Services.Users
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> ListAll();
        Task<Guid> RegisterUser(CreateUserDTO dto);
    }
}