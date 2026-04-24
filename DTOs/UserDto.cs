namespace RestautAppFinal.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; }
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public bool IsEmployee { get; set; }
        public string? PhoneNum { get; set; }
    }
}
