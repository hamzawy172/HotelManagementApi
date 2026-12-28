using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementApi.Models
{
    [Index(nameof(RoomNumber),IsUnique =true)]
    public class Room
    {
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required , MaxLength(50)]
        public string Type { get; set; }

        public int GuestId { get; set; }
        [ForeignKey(nameof(GuestId))]
        public Guest Guest { get; set; }

    }
}
