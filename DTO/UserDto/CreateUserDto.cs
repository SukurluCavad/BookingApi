using BookingApi.Entities;

namespace BookingApi.DTO.UserDto
{
    public class CreateUserDto
    {
        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";
        
    }
}
