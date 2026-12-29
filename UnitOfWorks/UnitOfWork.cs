using HotelManagementApi.CustomRepos.GuestRepos;
using HotelManagementApi.CustomRepos.StaffRepos;
using HotelManagementApi.Data;
using HotelManagementApi.Generic;
using HotelManagementApi.Models;

namespace HotelManagementApi.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MyContext c;

        public IStaffRepo Staff { get; }

        public IGuestRepo Guest { get; }

        public IGenericRepo<Room> Room { get; }

        public IGenericRepo<Department> Department { get; }

        public UnitOfWork(MyContext c, IStaffRepo staff, IGuestRepo guest, IGenericRepo<Room> room, IGenericRepo<Department> department)
        {
            this.c = c;
            Staff = staff;
            Guest = guest;
            Room = room;
            Department = department;
        }

        public async Task Save()
        {
            await c.SaveChangesAsync();
        }
    }
}
