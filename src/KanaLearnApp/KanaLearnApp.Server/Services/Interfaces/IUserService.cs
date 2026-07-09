using KanaLearnApp.Server.DTO.User;

namespace KanaLearnApp.Server.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDto> CreateUserAsync(CancellationToken cancellationToken = default);
    }
}
