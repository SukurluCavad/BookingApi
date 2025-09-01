using BookingApi.Entities;

namespace BookingApi.DTO.RoomDto
{
    public class CreateRoomDto
    {
        
        public string Name { get; set; } = "";

        public int Capasity { get; set; }
       
    }
}
