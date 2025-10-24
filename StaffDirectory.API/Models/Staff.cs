using System.ComponentModel.DataAnnotations;
namespace StaffDirectory.API.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string? FullName { get; set; }
        [MaxLength(100)]
        public string? Position { get; set; }
        [MaxLength(100)]
        public string? Department { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}
