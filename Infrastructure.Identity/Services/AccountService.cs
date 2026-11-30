using Core.Application.DTOs.User;
using Core.Application.Interfaces;
using Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<LoginResponseDto> AuthenticateAsync(LoginDto loginDto)
        {
            LoginResponseDto response = new()
            {
                Email = "",
                Id = "",
                LastName = "",
                Name = "",
                UserName = "",
                HasError = false,
                Errors = []
            };

            var user = await _userManager.FindByNameAsync(loginDto.UserName);
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("Email o contraseña incorrecta");
                return response;
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName ?? "", loginDto.Password, false, true);

            if (!result.Succeeded)
            {
                response.HasError = true;
                if (result.IsLockedOut)
                {
                    response.Errors.Add("Su cuenta ha sido bloqueada debido a multiples intentos de acceso fallidos. Intente nuevamente en 10 minutos.");
                }
                else
                {
                    response.Errors.Add("Email o contraseña incorrecta");
                }
                return response;
            }

            var rolesList = await _userManager.GetRolesAsync(user);

            response.Id = user.Id;
            response.Email = user.Email ?? "";
            response.UserName = user.UserName ?? "";
            response.Name = user.Name;
            response.LastName = user.LastName;
            response.IsVerified = true;
            response.Roles = rolesList.ToList();

            return response;
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<RegisterResponseDto> RegisterUser(RegisterUserDto registerUser)
        {
            RegisterResponseDto response = new()
            {
                Email = "",
                Id = "",
                LastName = "",
                Name = "",
                UserName = "",
                HasError = false,
                Errors = []
            };

            var userWithSameEmail = await _userManager.FindByNameAsync(registerUser.Email);
            if (userWithSameEmail != null)
            {
                response.HasError = true;
                response.Errors.Add("Este email ya esta registrado");
                return response;
            }

            AppUser user = new()
            {
                Name = registerUser.Name,
                LastName = registerUser.LastName,
                Email = registerUser.Email,
                UserName = registerUser.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, registerUser.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, registerUser.Role);
                var rolesList = await _userManager.GetRolesAsync(user);

                response.Id = user.Id;
                response.Email = user.Email ?? "";
                response.UserName = user.UserName ?? "";
                response.Name = user.Name;
                response.LastName = user.LastName;
                response.IsVerified = true;
                response.Roles = rolesList.ToList();

                return response;
            }

            response.HasError = true;
            response.Errors.AddRange(result.Errors.Select(s => s.Description));
            return response;
        }

        public async Task<List<UserDto>> GetAllUser()
        {
            var users = await _userManager.Users.ToListAsync();
            var listUsersDtos = new List<UserDto>();

            foreach (var item in users)
            {
                var roleList = await _userManager.GetRolesAsync(item);

                listUsersDtos.Add(new UserDto()
                {
                    Id = item.Id,
                    Email = item.Email ?? "",
                    LastName = item.LastName,
                    Name = item.Name,
                    UserName = item.UserName ?? "",
                    Phone = item.PhoneNumber,
                    IsVerified = true,
                    Role = roleList.FirstOrDefault() ?? ""
                });
            }

            return listUsersDtos;
        }

        public async Task<UserDto?> GetUserByUserName(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return null;
            }

            var rolesList = await _userManager.GetRolesAsync(user);

            return new UserDto()
            {
                Id = user.Id,
                Email = user.Email ?? "",
                LastName = user.LastName,
                Name = user.Name,
                UserName = user.UserName ?? "",
                Phone = user.PhoneNumber,
                IsVerified = true,
                Role = rolesList.FirstOrDefault() ?? ""
            };
        }

        public async Task<UserDto?> GetUserById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            var rolesList = await _userManager.GetRolesAsync(user);

            return new UserDto()
            {
                Id = user.Id,
                Email = user.Email ?? "",
                LastName = user.LastName,
                Name = user.Name,
                UserName = user.UserName ?? "",
                Phone = user.PhoneNumber,
                IsVerified = true,
                Role = rolesList.FirstOrDefault() ?? ""
            };
        }

        public async Task<UserResponseDto> DeleteAsync(string id)
        {
            UserResponseDto response = new() { HasError = false, Errors = [] };
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("No hay cuenta registrada con este Id");
                return response;
            }

            await _userManager.DeleteAsync(user);
            return response;
        }

        public async Task<EditResponseDto> EditUser(RegisterUserDto registerUser, bool? isCreated = false)
        {
            bool isNotCreated = !isCreated ?? false;
            EditResponseDto response = new()
            {
                Email = "",
                Id = "",
                LastName = "",
                Name = "",
                UserName = "",
                HasError = false,
                Errors = []
            };

            var userWithSameUserName = await _userManager.Users
                .FirstOrDefaultAsync(w => w.UserName == registerUser.Email && w.Id != registerUser.Id);

            if (userWithSameUserName != null)
            {
                response.HasError = true;
                response.Errors.Add($"El email {registerUser.Email} ya esta en el sistema");
                return response;
            }

            var user = await _userManager.FindByIdAsync(registerUser.Id);
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("No hay cuenta registrada con este Id");
                return response;
            }

            user.Name = registerUser.Name;
            user.LastName = registerUser.LastName;
            user.UserName = registerUser.Email;
            user.Email = registerUser.Email;
            user.EmailConfirmed = true;
            user.PhoneNumber = registerUser.Phone;

            if (!string.IsNullOrWhiteSpace(registerUser.Password) && isNotCreated)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resultChange = await _userManager.ResetPasswordAsync(user, token, registerUser.Password);

                if (resultChange != null && !resultChange.Succeeded)
                {
                    response.HasError = true;
                    response.Errors.AddRange(resultChange.Errors.Select(s => s.Description));
                    return response;
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                var rolesList = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, rolesList.ToList());
                await _userManager.AddToRoleAsync(user, registerUser.Role);

                var updatedRolesList = await _userManager.GetRolesAsync(user);

                response.Id = user.Id;
                response.Email = user.Email ?? "";
                response.UserName = user.UserName ?? "";
                response.Name = user.Name;
                response.LastName = user.LastName;
                response.Roles = updatedRolesList.ToList();

                return response;
            }

            response.HasError = true;
            response.Errors.AddRange(result.Errors.Select(s => s.Description));
            return response;
        }
    }
}
