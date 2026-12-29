using System.ComponentModel.DataAnnotations;

namespace HotelManagementApi.DTOs.GuestDto
{
    public class GuestUpdateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public List<int>? StaffIds { get; set; }

        public RoomDto.RoomDto? Room { get; set; }
    }
}
