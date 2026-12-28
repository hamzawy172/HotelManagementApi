using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementApi.Models
{
    public class Department
    {
        public int Id { get; set; }
        [Required , MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }

        public ICollection<Staff> Staff { get; set; } = new List<Staff>();




    }
}
