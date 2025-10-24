using StaffDirectory.API.Models;
namespace StaffDirectory.API.Services
{
    public interface IStaffService
    {
        Task<IEnumerable<Staff>> GetAllAsync();
        Task<Staff?> GetByIdAsync(int id);
        Task<Staff> CreateAsync(Staff staff);
        Task<bool> UpdateAsync(int id, Staff staff);
        Task<bool> DeleteAsync(int id);
    }
}
