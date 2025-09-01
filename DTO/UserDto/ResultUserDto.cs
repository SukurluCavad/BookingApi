using BookingApi.Entities;

namespace BookingApi.DTO.UserDto
{
    public class ResultUserDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public List<ResultUserBookingDto> Bookings { get; set; } = new List<ResultUserBookingDto>();
    }
}
