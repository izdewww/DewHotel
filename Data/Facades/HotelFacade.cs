using DewHotel4.Data.DTOs;
using DewHotel4.Data.Interfaces;

namespace DewHotel4.Data.Services
{
    public class HotelFacade
    {
        private readonly IUserService _userService;
        private readonly IReservationService _reservationService;
        private readonly ITransactionService _transactionService;

        public HotelFacade(
            IUserService userService,
            IReservationService reservationService,
            ITransactionService transactionService)
        {
            _userService = userService;
            _reservationService = reservationService;
            _transactionService = transactionService;
        }

        // ------------------ USERS ------------------
        public IEnumerable<UserDto> GetAllUsers() => _userService.GetAllUsers();
        public UserDto? GetUserById(int id) => _userService.GetById(id);

        public void CreateUser(UserDto user, string passwordHash) => _userService.CreateUser(user);
        public void UpdateUser(UserDto user) => _userService.UpdateUser(user);
        public void DeleteUser(int id) => _userService.DeleteUser(id);

        // In HotelFacade
        public UserDto? GetUserByUsername(string username) => _userService.GetByUsername(username);


        // ------------------ RESERVATIONS ------------------

        // Added optional includeArchived parameter
        public IEnumerable<ReservationDto> GetAllReservations(bool includeArchived = false) =>
            _reservationService.GetAllReservations(includeArchived);

        public ReservationDto? GetReservationById(int id) => _reservationService.GetById(id);
        public void CreateReservation(ReservationDto reservation) => _reservationService.CreateReservation(reservation);
        public void UpdateReservation(ReservationDto reservation) => _reservationService.UpdateReservation(reservation);
        public void ArchiveReservation(int id) => _reservationService.ArchiveReservation(id);

        /// <summary>
        /// Create a reservation and optionally record up to 2 payments.
        /// </summary>
        public void CreateReservationWithPayments(
            ReservationDto reservation,
            IEnumerable<TransactionDto> transactions)
        {
            if (transactions.Count() > 2)
                throw new ArgumentException("Only up to 2 transactions are allowed per reservation.");

            // Create reservation first
            _reservationService.CreateReservation(reservation);

            // Get the inserted reservation ID (simplified: fetch latest by employee & guest)
            var createdReservation = _reservationService
                .GetAllReservations()
                .OrderByDescending(r => r.Id)
                .FirstOrDefault(r => r.EmployeeId == reservation.EmployeeId && r.GuestName == reservation.GuestName);

            if (createdReservation == null)
                throw new InvalidOperationException("Reservation could not be created.");

            foreach (var trx in transactions)
            {
                trx.ReservationId = createdReservation.Id;
                _transactionService.CreateTransaction(trx);
            }
        }

        // ------------------ TRANSACTIONS ------------------
        public IEnumerable<TransactionDto> GetAllTransactions() => _transactionService.GetAllTransactions();
        public TransactionDto? GetTransactionById(int id) => _transactionService.GetById(id);

        /// <summary>
        /// Calculate total payments made for a reservation
        /// </summary>
        public decimal GetTotalPaymentsForReservation(int reservationId) =>
            _transactionService
                .GetAllTransactions()
                .Where(t => t.ReservationId == reservationId)
                .Sum(t => t.Amount);

        /// <summary>
        /// Convenience: calculate remaining balance for a reservation
        /// </summary>
        public decimal GetRemainingBalance(int reservationId)
        {
            var reservation = _reservationService.GetById(reservationId);
            if (reservation == null) throw new InvalidOperationException("Reservation not found");

            var paid = GetTotalPaymentsForReservation(reservationId);
            return reservation.TotalAmount - paid;
        }

        public void CreateTransaction(TransactionDto transaction) => _transactionService.CreateTransaction(transaction);

        // ------------------ STATUS HELPERS ------------------

        public bool IsArchived(ReservationDto reservation) => reservation.Status == "Archived";
        public IEnumerable<ReservationDto> GetActiveReservations() =>
            _reservationService.GetAllReservations().Where(r => r.Status != "Archived");
    }
}
