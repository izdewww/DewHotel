using DewHotel4.Data.DTOs;

public interface IReservationService
{
    IEnumerable<ReservationDto> GetAllReservations(bool includeArchived = false);
    ReservationDto? GetById(int id);
    void CreateReservation(ReservationDto reservation);
    void UpdateReservation(ReservationDto reservation);
    void ArchiveReservation(int id);
}
