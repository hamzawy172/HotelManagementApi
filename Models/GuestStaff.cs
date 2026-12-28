using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementApi.Models
{
    public class GuestStaff
    {
        public int Id { get; set; }

        public int GuestId { get; set; }
        [ForeignKey(nameof(GuestId))]
        public Guest Guest { get; set; }

        public int StaffId { get; set; }
        [ForeignKey(nameof(StaffId))]
        public Staff Staff { get; set; }

    }
}
