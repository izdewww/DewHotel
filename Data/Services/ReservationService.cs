using DewHotel4.Data.DTOs;
using DewHotel4.Data.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DewHotel4.Data.Services
{
    public class ReservationService : IReservationService
    {
        private readonly DatabaseService _db;
        public ReservationService(DatabaseService db) => _db = db;

        public IEnumerable<ReservationDto> GetAllReservations(bool includeArchived = false)
        {
            var sql = @"
                SELECT Id, GuestName, CheckIn, CheckOut, RoomNumber, EmployeeId, TotalAmount, Status
                FROM Reservations";

            if (!includeArchived)
                sql += " WHERE Status <> 'Archived'";

            var dt = _db.ExecuteQuery(sql);

            foreach (DataRow row in dt.Rows)
            {
                yield return new ReservationDto
                {
                    Id = (int)row["Id"],
                    GuestName = row["GuestName"].ToString()!,
                    CheckIn = (DateTime)row["CheckIn"],
                    CheckOut = (DateTime)row["CheckOut"],
                    RoomNumber = (int)row["RoomNumber"],
                    EmployeeId = row["EmployeeId"] as int?, // nullable
                    TotalAmount = (decimal)row["TotalAmount"],
                    Status = row["Status"].ToString()!
                };
            }
        }

        public ReservationDto? GetById(int id)
        {
            var dt = _db.ExecuteQuery(
                @"SELECT Id, GuestName, CheckIn, CheckOut, RoomNumber, EmployeeId, TotalAmount, Status
                  FROM Reservations 
                  WHERE Id=@Id",
                new SqlParameter("@Id", id));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new ReservationDto
            {
                Id = (int)row["Id"],
                GuestName = row["GuestName"].ToString()!,
                CheckIn = (DateTime)row["CheckIn"],
                CheckOut = (DateTime)row["CheckOut"],
                RoomNumber = (int)row["RoomNumber"],
                EmployeeId = row["EmployeeId"] as int?, // nullable
                TotalAmount = (decimal)row["TotalAmount"],
                Status = row["Status"].ToString()!
            };
        }

        public void CreateReservation(ReservationDto reservation)
        {
            _db.ExecuteNonQuery(
                @"INSERT INTO Reservations (GuestName, CheckIn, CheckOut, RoomNumber, EmployeeId, TotalAmount, Status)
                  VALUES (@GuestName, @CheckIn, @CheckOut, @RoomNumber, @EmployeeId, @TotalAmount, @Status)",
                new SqlParameter("@GuestName", reservation.GuestName),
                new SqlParameter("@CheckIn", reservation.CheckIn),
                new SqlParameter("@CheckOut", reservation.CheckOut),
                new SqlParameter("@RoomNumber", reservation.RoomNumber),
                new SqlParameter("@EmployeeId", (object?)reservation.EmployeeId ?? DBNull.Value), // nullable
                new SqlParameter("@TotalAmount", reservation.TotalAmount),
                new SqlParameter("@Status", reservation.Status ?? "Confirmed"));
        }

        public void UpdateReservation(ReservationDto reservation)
        {
            _db.ExecuteNonQuery(
                @"UPDATE Reservations
                  SET GuestName=@GuestName, CheckIn=@CheckIn, CheckOut=@CheckOut, 
                      RoomNumber=@RoomNumber, EmployeeId=@EmployeeId, TotalAmount=@TotalAmount,
                      Status=@Status
                  WHERE Id=@Id",
                new SqlParameter("@GuestName", reservation.GuestName),
                new SqlParameter("@CheckIn", reservation.CheckIn),
                new SqlParameter("@CheckOut", reservation.CheckOut),
                new SqlParameter("@RoomNumber", reservation.RoomNumber),
                new SqlParameter("@EmployeeId", (object?)reservation.EmployeeId ?? DBNull.Value), // nullable
                new SqlParameter("@TotalAmount", reservation.TotalAmount),
                new SqlParameter("@Status", reservation.Status ?? "Confirmed"),
                new SqlParameter("@Id", reservation.Id));
        }

        public void ArchiveReservation(int id)
        {
            _db.ExecuteNonQuery(
                @"UPDATE Reservations
                  SET Status='Archived'
                  WHERE Id=@Id",
                new SqlParameter("@Id", id));
        }
    }
}
