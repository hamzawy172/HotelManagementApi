using AutoMapper;
using HotelManagementApi.DTOs.DepartmentDto;
using HotelManagementApi.Models;

namespace HotelManagementApi.Mappings
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Department, DepartmentDto>();
            CreateMap<DepartmentCreateDto, Department>();
        }
    }
}
