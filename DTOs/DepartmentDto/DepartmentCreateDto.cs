using System.ComponentModel.DataAnnotations;
using HotelManagementApi.Models;

namespace HotelManagementApi.DTOs.DepartmentDto
{
    public class DepartmentCreateDto
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }

    }
}
