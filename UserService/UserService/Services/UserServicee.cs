using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.DTOs;
using UserService.Messaging;
using UserService.Models;

namespace UserService.Services
{
    public class UserServicee : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordService _passwordService;
        private readonly RabbitMqPublisher _rabbitMqPublisher;

        public UserServicee(AppDbContext context, IPasswordService passwordService, RabbitMqPublisher rabbitMqPublisher)
        {
            _context = context;
            _passwordService = passwordService;
            _rabbitMqPublisher = rabbitMqPublisher;
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> LoginAsync(LoginDto loginDto)
        {
      
            var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null)
            {
                throw new Exception("User not found");
            }

            if (!_passwordService.VerifyPassword(loginDto.Password, user.HashedPassword))
            {
                throw new Exception("Invalid Cardentials");
            }

            return user;
        }

        public async Task<User> Register(RegisterDto registerDto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            {
                throw new Exception("Email already in use");
            }

            var hashedPassword = _passwordService.HashPassword(registerDto.Password);
            var user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                HashedPassword = hashedPassword
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return null;
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            await _rabbitMqPublisher.PublishUserDeleted(id);
            return user;
        }
    }
}
