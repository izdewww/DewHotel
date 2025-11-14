using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DewHotel4.Data.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? GuestName { get; set; }

        [Required]
        public DateTime CheckIn { get; set; }

        [Required]
        public DateTime CheckOut { get; set; }

        [Required]
        public int RoomNumber { get; set; }

        [ForeignKey("User")]
        public int EmployeeId { get; set; } // receptionist who handled it
        public required User Employee { get; set; }

        // Optional: total cost can be calculated
        public decimal TotalAmount { get; set; }
    }
}
