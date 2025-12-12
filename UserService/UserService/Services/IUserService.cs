using Microsoft.AspNetCore.Mvc;
using UserService.DTOs;
using UserService.Models;

namespace UserService.Services
{
    public interface IUserService
    {
        Task<User> Register(RegisterDto registerDto);
        Task<User> LoginAsync(LoginDto loginDto);
        Task<User> GetByIdAsync(int id);
        Task<User> DeleteUserAsync(int id);
    }
}
