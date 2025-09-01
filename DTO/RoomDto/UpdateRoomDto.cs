using BookingApi.Entities;

namespace BookingApi.DTO.RoomDto
{
    public class UpdateRoomDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int Capasity { get; set; }
       
    }
}
