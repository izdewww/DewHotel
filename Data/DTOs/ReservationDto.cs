namespace DewHotel4.Data.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int RoomNumber { get; set; } = 1;
        public DateTime CheckIn { get; set; } = DateTime.Today;
        public DateTime CheckOut { get; set; } = DateTime.Today.AddDays(1);
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; } = 0;
        public int? EmployeeId { get; set; }
    }
}
