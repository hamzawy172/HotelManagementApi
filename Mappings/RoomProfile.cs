using AutoMapper;
using HotelManagementApi.DTOs.RoomDto;
using HotelManagementApi.Models;

namespace HotelManagementApi.Mappings
{
    public class RoomProfile : Profile
    {
        public RoomProfile() {
            CreateMap<Room, RoomDto>();
        }
    }
}
