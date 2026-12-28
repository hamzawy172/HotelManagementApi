using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementApi.Models
{
    public class Guest
    {
        public int Id { get; set; }
        [Required , MaxLength(100)]
        public string Name { get; set; }
        [Required , EmailAddress]
        public string Email { get; set; }
        public ICollection<GuestStaff> guestStaff { get; set; } = new List<GuestStaff>();
        public Room Room { get; set; }

    }
}
