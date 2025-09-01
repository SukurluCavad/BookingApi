namespace BookingApi.DTO.BookingDto
{
    public class UpdateBookingDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; } = DateTime.UtcNow;
    }
}
