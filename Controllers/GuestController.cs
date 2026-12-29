using AutoMapper;
using HotelManagementApi.DTOs.GuestDto;
using HotelManagementApi.Models;
using HotelManagementApi.UnitOfWorks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IUnitOfWork u;
        private readonly IMapper mapper;

        public GuestController(IUnitOfWork u, IMapper mapper)
        {
            this.u = u;
            this.mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> AddGuest(GuestCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var guest = mapper.Map<Guest>(dto);

            if (dto.StaffIds != null && dto.StaffIds.Any())
            {
                var staff = await u.Staff.GetStaffsById(dto.StaffIds);

                if (staff.Count != dto.StaffIds.Distinct().Count())
                    return BadRequest();

                guest.guestStaff = staff.Select(s => new GuestStaff
                {
                    StaffId = s.Id
                }).ToList();
            }

            await u.Guest.Add(guest);
            await u.Save();

            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var guest = await u.Guest.GetAllGuestWithRooms();
            var data = mapper.Map<List<GuestDto>>(guest);

            return Ok(data);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id, GuestUpdateDto dto)
        {
            var guest = await u.Guest.GetGuestWithRoom(id);

            if (guest == null)
                return NotFound();

            mapper.Map(dto, guest);

            if (dto.Room != null)
            {
                if (guest.Room == null)
                    guest.Room = mapper.Map<Room>(dto.Room);
                else
                    mapper.Map(dto.Room, guest.Room);
            }

            if (dto.StaffIds != null)
            {
                var staff = await u.Staff.GetStaffsById(dto.StaffIds);

                if (staff.Count != dto.StaffIds.Distinct().Count())
                    return BadRequest("Invalid Staff ID");

                guest.guestStaff = staff.Select(s => new GuestStaff
                {
                    StaffId = s.Id
                }).ToList();
            }

            u.Guest.Update(guest);

            await u.Save();

            return Ok();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> delete(int id)
        {
            var data = await u.Guest.GetById(id);
            if (data == null)
            {
                return NotFound();
            }
            u.Guest.Delete(id);
            await u.Save();

            return Ok();
        }

    }
}
