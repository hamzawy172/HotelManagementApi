using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelManagementApi.Models;

namespace HotelManagementApi.DTOs.RoomDto
{
    public class RoomDto
    {
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required, MaxLength(50)]
        public string Type { get; set; }

        public int GuestId { get; set; }
    }
}
