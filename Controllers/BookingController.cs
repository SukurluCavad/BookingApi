using BookingApi.DAL;
using BookingApi.DTO.BookingDto;
using BookingApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {

        private readonly AppDbContext _context;

        public BookingController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]

        public async Task<IActionResult> GetBookings()
        {
            var bookings = await _context.Bookings
                .ToListAsync();

            return Ok(bookings);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking is null)
                return NotFound($"{id} dili booking yoxdur");

            var result = new ResultBookingDto
            {
                Id = booking.Id,
                UserId=booking.UserId,
                RoomId=booking.RoomId,
                StartDate = booking.StartDate,
                EndDate=booking.EndDate
          

            };
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            var booking = new Booking
            {
                UserId = dto.UserId,
                RoomId = dto.RoomId,
            };
            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();

            var result = new ResultBookingDto
            {
                Id = booking.Id,
                UserId = booking.UserId,
                RoomId = booking.RoomId,
                StartDate = booking.StartDate,
                EndDate = booking.EndDate

            };

            return CreatedAtAction(nameof(GetBooking), new {id=booking.Id}, result);
            
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateBooking(int id,UpdateBookingDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var booking = await _context.Bookings.FindAsync(id);

            if (booking is null)
                return NotFound($"{id} idli booking yoxdur");

            booking.StartDate = dto.StartDate;
            booking.EndDate = dto.EndDate;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking is null)
                return NotFound($"{id} idli booking yoxdur");

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
