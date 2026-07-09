using KanaLearnApp.Server.Domain;
using KanaLearnApp.Server.DTO.User;
using KanaLearnApp.Server.Services.Interfaces;
namespace KanaLearnApp.Server.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationContext _context;

        public UserService(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<UserDto> CreateUserAsync(CancellationToken cancellationToken = default)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                CreatedAtUtc = DateTime.UtcNow,
                LastSeenAtUtc = DateTime.UtcNow
            };

            _context.Users.Add(user);

            await _context.SaveChangesAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            return new UserDto
            {
                UserId = user.Id
            };
        }
    }
}
