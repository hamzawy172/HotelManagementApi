using System.ComponentModel.DataAnnotations;
using HotelManagementApi.DTOs.RoomDto;

namespace HotelManagementApi.DTOs.GuestDto
{
    public class GuestCreateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public List<int>? StaffIds { get; set; }
        public RoomDto.RoomDto ?Room { get; set; }
    }
}
