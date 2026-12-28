using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelManagementApi.DTOs.DepartmentDto;
using HotelManagementApi.Models;

namespace HotelManagementApi.DTOs.StaffDto
{
    public class StaffDto
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }

        public int DepartmentId { get; set; }

        public DepartmentDto.DepartmentDto Department { get; set; }
    }
}
