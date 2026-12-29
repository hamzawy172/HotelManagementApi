using HotelManagementApi.Data;
using HotelManagementApi.Generic;
using HotelManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementApi.CustomRepos.StaffRepos
{
    public class StaffRepo : GenericRepo<Staff>, IStaffRepo
    {
        private readonly MyContext c;
        public StaffRepo(MyContext c) : base(c) 
        {
            this.c = c;
        }
        public async Task<Staff> GetByIdWithDepartment(int id)
        {
            var data = await c.Staffs.Include(a => a.Department).FirstOrDefaultAsync(a => a.Id == id);
            return data;
        }
        public async Task<ICollection<Staff>> GetStaffsById(ICollection<int> ids)
        {
            return await c.Staffs.Where(e => ids.Contains(e.Id)).ToListAsync();
        }
    }
}
