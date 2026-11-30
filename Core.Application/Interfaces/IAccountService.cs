using Core.Application.DTOs.User;
namespace Core.Application.Interfaces
{
    public interface IAccountService
    {
        Task<LoginResponseDto> AuthenticateAsync(LoginDto loginDto);
        Task<UserResponseDto> DeleteAsync(string id);
        Task<EditResponseDto> EditUser(RegisterUserDto registerUser, bool? isCreated = false);
        Task<List<UserDto>> GetAllUser();
        Task<UserDto?> GetUserById(string Id);
        Task<UserDto?> GetUserByUserName(string userName);
        Task<RegisterResponseDto> RegisterUser(RegisterUserDto registerUser);
        Task SignOutAsync();
    }
}
