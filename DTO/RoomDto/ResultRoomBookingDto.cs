using BookingApi.Entities;

namespace BookingApi.DTO.RoomDto
{
    public class ResultRoomBookingDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }
       

        public int RoomId { get; set; }
        

        public string StartDate { get; set; } = " ";
        public string EndDate { get; set; } = " ";
    }
}
