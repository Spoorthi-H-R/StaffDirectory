using Microsoft.IdentityModel.Tokens;
using StaffDirectory.API.Models;
using StaffDirectory.API.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace StaffDirectory.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        public AuthService(IUserRepository userRepo, IConfiguration config) { _userRepo = userRepo; _config = config; }

        public async Task<User> RegisterAsync(string username, string password)
        {
            // create password hash
            using var hmac = new HMACSHA512();
            var user = new User { Username = username, PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password)), PasswordSalt = hmac.Key };
            return await _userRepo.CreateAsync(user);
        }

        public async Task<string?> LoginAsync(string username, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(username);
            if (user == null) return null;
            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            if (!computed.SequenceEqual(user.PasswordHash)) return null;

            // create token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "ChangeThisToASecretKeyForDev"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var claims = new[] { new Claim(ClaimTypes.Name, user.Username ?? "") };
            var token = new JwtSecurityToken(issuer: _config["Jwt:Issuer"], claims: claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
