using System.ComponentModel.DataAnnotations;

namespace HotelManagementApi.DTOs.StaffDto
{
    public class StaffCreateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }

        public int DepartmentId { get; set; }
    }
}
