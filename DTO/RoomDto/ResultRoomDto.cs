using BookingApi.Entities;

namespace BookingApi.DTO.RoomDto
{
    public class ResultRoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int Capasity { get; set; }
        public List<ResultRoomBookingDto> Bookings { get; set; } = new List<ResultRoomBookingDto>();
    }
}
