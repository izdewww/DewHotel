using System.ComponentModel.DataAnnotations;

namespace DewHotel4.Data.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string? FullName { get; set; }

        [Required, MaxLength(50)]
        public required string Username { get; set; }

        [Required]
        public required string PasswordHash { get; set; } // store hashed passwords

        [Required, MaxLength(50)]
        public required string Role { get; set; } // e.g., "Receptionist", "Manager"
    }
}
