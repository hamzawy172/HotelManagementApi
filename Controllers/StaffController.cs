using AutoMapper;
using HotelManagementApi.DTOs.StaffDto;
using HotelManagementApi.Models;
using HotelManagementApi.UnitOfWorks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IUnitOfWork u;
        private readonly IMapper mapper;

        public StaffController(IUnitOfWork u, IMapper mapper)
        {
            this.u = u;
            this.mapper = mapper;
        }
        [HttpPost]
        public async Task<IActionResult> AddStaff(StaffCreateDto dto)
        {
            if (dto == null)
            {
                return BadRequest();
            }
            var data = mapper.Map<Staff>(dto);
            await u.Staff.Add(data);
            await u.Save();

            return Ok();
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await u.Staff.GetByIdWithDepartment(id);
            if (staff == null)
            {
                return NotFound();
            }
            var data = mapper.Map<StaffDto>(staff);
            return Ok(data);
        }
    }
}
