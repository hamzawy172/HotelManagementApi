using AutoMapper;
using HotelManagementApi.DTOs.DepartmentDto;
using HotelManagementApi.Models;
using HotelManagementApi.UnitOfWorks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IUnitOfWork u;
        private readonly IMapper mapper;
        public DepartmentsController(IUnitOfWork u , IMapper mapper)
        {
            this.u = u;
            this.mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> CreateDepartment(DepartmentCreateDto dto)
        {
            if(dto == null)
            {
                return BadRequest();
            }
            var data = mapper.Map<Department>(dto);
            await u.Department.Add(data);
            await u.Save();

            return Ok();
        }

    }
}
