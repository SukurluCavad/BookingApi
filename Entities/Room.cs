using System.Reflection.Metadata.Ecma335;

namespace BookingApi.Entities
{
    public class Room
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int Capasity { get; set; }
        public List<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
