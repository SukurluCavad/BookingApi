using BookingApi.DAL;
using BookingApi.DTO.BookingDto;
using BookingApi.DTO.RoomDto;
using BookingApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]

        public async Task<IActionResult> GetRooms()
        {
            var rooms = await _context.Rooms
                .Include(r => r.Bookings).Select(r => new ResultRoomDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capasity = r.Capasity,
                    Bookings = r.Bookings.Select(ro => new ResultRoomBookingDto
                    {
                        Id = ro.Id,
                        UserId = ro.UserId,
                        RoomId = ro.RoomId,
                        StartDate = ro.StartDate.ToString("dd-MM-yyyy"),
                        EndDate = ro.EndDate.ToString("dd-MM-yyyy")
                    }).ToList()

                }).ToListAsync();

            

            return Ok(rooms);
        }


        [HttpGet("{id}")]

        public async Task<IActionResult> GetRoom(int id)
        {
            var room=await _context.Rooms
                .Include(r=>r.Bookings).FirstOrDefaultAsync(r=>r.Id == id);

            if (room is null)
                return NotFound($"{id} idli room yoxdur");

            var result = new ResultRoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Capasity = room.Capasity,
                Bookings = room.Bookings.Select(r => new ResultRoomBookingDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    RoomId = r.RoomId,
                    StartDate = r.StartDate.ToString("dd-MM-yyyy"),
                    EndDate = r.EndDate.ToString("dd-MM-yyyy")
                }).ToList()
            };

            return Ok(result);
        }

        [HttpPost]

        public async Task<IActionResult> CreateRoom(CreateRoomDto dto)
        {
            var room = new Room
            {
                Name = dto.Name,
                Capasity = dto.Capasity,
            };
            await _context.Rooms.AddAsync(room);
            await _context.SaveChangesAsync();

            var result = new ResultRoomDto
            {
                Id = room.Id,
                Name = room.Name,
                Capasity = room.Capasity,
                Bookings = room.Bookings.Select(r => new ResultRoomBookingDto
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    RoomId = r.RoomId,
                    StartDate = r.StartDate.ToString("dd-MM-yyyy"),
                    EndDate = r.EndDate.ToString("dd-MM-yyyy")
                }).ToList()
            };

            return CreatedAtAction(nameof(GetRoom), new {id=room.Id}, result);

        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateRoom(int id,UpdateRoomDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var room=await _context.Rooms.FindAsync(id);

            if (room is null)
                return NotFound($"{id} idli room yoxdur");

            room.Name = dto.Name;   
            room.Capasity= dto.Capasity;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteRoom(int id)
        {
            var room = await _context.Rooms.FindAsync(id);


            if (room is null)
                return NotFound($"{id} idli room yoxdur");

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
