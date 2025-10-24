using StaffDirectory.API.Models;
using StaffDirectory.API.Repositories;
namespace StaffDirectory.API.Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepository _repo;
        public StaffService(IStaffRepository repo) { _repo = repo; }
        public async Task<Staff> CreateAsync(Staff staff) => await _repo.AddAsync(staff);
        public async Task<bool> DeleteAsync(int id) { if (!await _repo.ExistsAsync(id)) return false; await _repo.DeleteAsync(id); return true; }
        public async Task<IEnumerable<Staff>> GetAllAsync() => await _repo.GetAllAsync();
        public async Task<Staff?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);
        public async Task<bool> UpdateAsync(int id, Staff staff) { if (id != staff.Id || !await _repo.ExistsAsync(id)) return false; await _repo.UpdateAsync(staff); return true; }
    }
}
