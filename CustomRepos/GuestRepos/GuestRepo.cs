using HotelManagementApi.Data;
using HotelManagementApi.Generic;
using HotelManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementApi.CustomRepos.GuestRepos
{
    public class GuestRepo : GenericRepo<Guest>, IGuestRepo
    {
        private readonly MyContext c;
        public GuestRepo(MyContext c) : base(c)
        {
            this.c = c;
        }

        public async Task<List<Guest>> GetAllGuestWithRooms()
        {
            var data = await c.guests.Include(a => a.guestStaff).ThenInclude(a=>a.Staff).Include(a => a.Room).ToListAsync();
            return data;
        }

        public async Task<Guest> GetGuestWithRoom(int id)
        {
            var data = await c.guests.Include(a => a.guestStaff).ThenInclude(a => a.Staff).Include(a => a.Room).FirstOrDefaultAsync(a => a.Id == id);
            return data;
        }
    }
}
