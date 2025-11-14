namespace DewHotel4.Data.DTOs
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public int ReservationId { get; set; }
        public string Type { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
