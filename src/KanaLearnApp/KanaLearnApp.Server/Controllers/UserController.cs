using KanaLearnApp.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace KanaLearnApp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser()
        {
            return Ok(await _userService.CreateUserAsync());
        }
    }
}
