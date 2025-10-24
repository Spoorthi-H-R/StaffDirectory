using Microsoft.EntityFrameworkCore;
using StaffDirectory.API.Data;
using StaffDirectory.API.Models;
namespace StaffDirectory.API.Repositories
{
    public class StaffRepository : IStaffRepository
    {
        private readonly AppDbContext _db;
        public StaffRepository(AppDbContext db) { _db = db; }
        public async Task<Staff> AddAsync(Staff staff) { _db.Staffs.Add(staff); await _db.SaveChangesAsync(); return staff; }
        public async Task DeleteAsync(int id) { var e = await _db.Staffs.FindAsync(id); if (e!=null){ _db.Staffs.Remove(e); await _db.SaveChangesAsync(); } }
        public async Task<IEnumerable<Staff>> GetAllAsync() => await _db.Staffs.AsNoTracking().ToListAsync();
        public async Task<Staff?> GetByIdAsync(int id) => await _db.Staffs.FindAsync(id);
        public async Task UpdateAsync(Staff staff) { _db.Entry(staff).State = EntityState.Modified; await _db.SaveChangesAsync(); }
        public async Task<bool> ExistsAsync(int id) => await _db.Staffs.AnyAsync(s => s.Id==id);
    }
}
