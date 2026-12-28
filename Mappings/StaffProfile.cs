using AutoMapper;
using HotelManagementApi.DTOs.StaffDto;
using HotelManagementApi.Models;

namespace HotelManagementApi.Mappings
{
    public class StaffProfile : Profile
    {
        public StaffProfile()
        {
            CreateMap<Staff, StaffDto>();
            CreateMap<StaffCreateDto, Staff>();
        }
    }
}
