using System.ComponentModel.DataAnnotations;
using HotelManagementApi.DTOs.RoomDto;

namespace HotelManagementApi.DTOs.GuestDto
{
    public class GuestDto
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public RoomDto.RoomDto room { get; set; }
    }
}
