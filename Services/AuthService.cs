using System.Diagnostics.Eventing.Reader;
using Microsoft.EntityFrameworkCore;
using RestorantApi.DTOs.UserDtos;
using RestorantApi.Modules;
using RestorantApi.Repositories;
using RestorantApi.Services.Interfaces;

namespace RestorantApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _repository;
        private readonly JwtService _jwt;
        public AuthService(IRepository<User> repository, JwtService jwt)
        {
            _jwt = jwt;
            _repository = repository;
        }

        public async Task<string?> LoginAsync(LoginDto dto)
        {
            var user = await _repository.Query().FirstOrDefaultAsync(u => u.UserName.ToLower() == dto.UserName.ToLower());
            if (user == null) return null!;
            bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!ok) return null!;
            return _jwt.GenerateToken(user);
        }

        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var exsiting = await _repository.Query()
            .FirstOrDefaultAsync(u => u.UserName.ToLower() == dto.UserName.ToLower());
            if (exsiting != null) return false;

            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}