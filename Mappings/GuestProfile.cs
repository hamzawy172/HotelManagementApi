using AutoMapper;
using HotelManagementApi.DTOs.GuestDto;
using HotelManagementApi.DTOs.RoomDto;
using HotelManagementApi.Models;

namespace HotelManagementApi.Mappings
{
    public class GuestProfile : Profile
    {
        public GuestProfile()
        {
            CreateMap<Guest, GuestDto>();
            CreateMap<GuestCreateDto, Guest>();
            CreateMap<GuestUpdateDto, Guest>();
            CreateMap<RoomDto, Room>();


        }
    }
}
