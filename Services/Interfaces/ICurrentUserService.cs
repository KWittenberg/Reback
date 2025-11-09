namespace Reback.Services.Interfaces;

public interface ICurrentUserService
{
    Task<UserDto?> GetUserAsync();
}