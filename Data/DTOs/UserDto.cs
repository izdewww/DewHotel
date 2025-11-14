namespace DewHotel4.Data.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = null!;
    }
}
