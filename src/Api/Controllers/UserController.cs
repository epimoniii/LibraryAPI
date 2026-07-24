using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Services.Users;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.src.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAll()
        {
            return Ok(await this._userService.ListAll());
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Guid>> Register(
            [FromBody] CreateUserDTO user)
        {
            var guid = await this._userService.RegisterUser(user);
            return Ok(guid);
        }
    }
}
