using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementApi.Models
{
    public class Staff
    {
        public int Id { get; set; }
        [Required , MaxLength(100)]
        public string Name { get; set; }
        [Required , EmailAddress]
        public string Email { get; set; }
        public string? Phone {  get; set; }

        public ICollection<GuestStaff> guestStaff { get; set; } = new List<GuestStaff>();
        public int DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; }

    }
}
