using HotelManagementApi.Generic;
using HotelManagementApi.Models;

namespace HotelManagementApi.CustomRepos.GuestRepos
{
    public interface IGuestRepo : IGenericRepo<Guest>
    {
        Task<List<Guest>> GetAllGuestWithRooms();
        Task<Guest> GetGuestWithRoom(int id);
    }
}
