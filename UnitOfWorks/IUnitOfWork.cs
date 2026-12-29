using HotelManagementApi.CustomRepos.GuestRepos;
using HotelManagementApi.CustomRepos.StaffRepos;
using HotelManagementApi.Generic;
using HotelManagementApi.Models;

namespace HotelManagementApi.UnitOfWorks
{
    public interface IUnitOfWork
    {
        IStaffRepo Staff { get; }
        IGuestRepo Guest { get; }
        IGenericRepo<Room> Room { get; }
        IGenericRepo<Department> Department { get; }

        Task Save();
    }
}
