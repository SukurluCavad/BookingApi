using BookingApi.DAL;
using BookingApi.DTO.UserDto;
using BookingApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Include(u => u.Bookings).Select(u => new ResultUserDto
                {
                    Id = u.Id,
                    FullName=u.FullName,
                    Email=u.Email,
                    Bookings=u.Bookings.Select(u=>new ResultUserBookingDto
                    {
                        Id = u.Id,
                        UserId=u.UserId,
                        RoomId=u.RoomId,
                        StartDate=u.StartDate,
                        EndDate=u.EndDate,

                    }).ToList()

                }).ToListAsync();

            return Ok(users);
        }


        [HttpGet("{id}")]

        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Bookings).FirstOrDefaultAsync(u => u.Id == id);

            if (user is null)
                return NotFound($"{id} idli user yoxdur");

            var result = new ResultUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Bookings = user.Bookings.Select(u => new ResultUserBookingDto
                {
                    Id = u.Id,
                    UserId = u.UserId,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList(),


            };

            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto dto)
        {
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var result = new ResultUserDto
            {
                Id = user.Id,
                FullName = dto.FullName,
                Email = dto.Email,
              
            };

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateUser(int id,UpdateUserDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            var user=await _context.Users
                .Include(u=>u.Bookings).FirstOrDefaultAsync(u=>u.Id == id);

            if (user is null)
                return NotFound($"{id} idli user yoxdur");

            user.FullName = dto.FullName;
            user.Email=dto.Email;

            await _context.SaveChangesAsync();

            var result = new ResultUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Bookings = user.Bookings.Select(u => new ResultUserBookingDto
                {
                    Id = u.Id,
                    UserId = u.Id,
                    StartDate = u.StartDate,
                    EndDate = u.EndDate,
                }).ToList()
            };

            return Ok(result);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user is null)
                return NotFound($"{id} idli user yoxdur");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
