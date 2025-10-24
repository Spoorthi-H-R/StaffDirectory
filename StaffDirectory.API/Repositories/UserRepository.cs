using Microsoft.EntityFrameworkCore;
using StaffDirectory.API.Data;
using StaffDirectory.API.Models;

namespace StaffDirectory.API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) { _db = db; }
        public async Task<User?> GetByUsernameAsync(string username) => await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);
        public async Task<User> CreateAsync(User user) { _db.Users.Add(user); await _db.SaveChangesAsync(); return user; }
    }
}
