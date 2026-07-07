using KanaLearnApp.Server.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KanaLearnApp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {
        private readonly ApplicationContext _context;

        public UserController(ApplicationContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult CreateUser()
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                CreatedAtUtc = DateTime.UtcNow,
                LastSeenAtUtc = DateTime.UtcNow
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            return Ok(user.Id);
        }
    }
}
