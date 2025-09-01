using BookingApi.Entities;

namespace BookingApi.DTO.BookingDto
{
    public class ResultBookingDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
       

        public int RoomId { get; set; }
        

        public DateTime StartDate { get; set; } =DateTime.UtcNow;
        public DateTime EndDate { get; set; } =DateTime.UtcNow;
    }
}
