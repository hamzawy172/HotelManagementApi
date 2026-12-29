using HotelManagementApi.Generic;
using HotelManagementApi.Models;

namespace HotelManagementApi.CustomRepos.StaffRepos
{
    public interface IStaffRepo : IGenericRepo<Staff>
    {
        Task<Staff> GetByIdWithDepartment(int id);
        Task<ICollection<Staff>> GetStaffsById(ICollection<int> ids);
    }
}
