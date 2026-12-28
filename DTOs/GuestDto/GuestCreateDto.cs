using System.ComponentModel.DataAnnotations;

namespace HotelManagementApi.DTOs.GuestDto
{
    public class GuestCreateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public List<int>? StaffIds { get; set; }

        public string? RoomNumber { get; set; }

        public string? RoomType { get; set; }
    }
}
