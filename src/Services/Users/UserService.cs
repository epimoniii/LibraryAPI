using AutoMapper;
using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Domain.Models;
using LibraryAPI.src.Domain.Repositories.Users;

namespace LibraryAPI.src.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }


        public async Task<Guid> RegisterUser(CreateUserDTO dto)
        {
            var user = new Domain.Models.User()
            {
                Name = dto.Name,
                Email = dto.Email,
                RegisteredDate = DateTime.Now,
            };
            var guid = await _repository.AddUserAsync(user);
            return guid;
        }

        public async Task<IEnumerable<UserDTO>> ListAll()
        {
            var users = await _repository.GetAllUsersAsync();
            return _mapper.Map<IEnumerable<UserDTO>>(users);
        }
    }
}
