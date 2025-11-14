using DewHotel4.Data.DTOs;
using DewHotel4.Data.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DewHotel4.Data.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly DatabaseService _db;
        public TransactionService(DatabaseService db) => _db = db;

        public IEnumerable<TransactionDto> GetAllTransactions()
        {
            var dt = _db.ExecuteQuery(@"
                SELECT Id, ReservationId, Type, Amount, CreatedAt 
                FROM Transactions");

            foreach (DataRow row in dt.Rows)
            {
                yield return new TransactionDto
                {
                    Id = (int)row["Id"],
                    ReservationId = (int)row["ReservationId"],
                    Type = row["Type"].ToString()!,
                    Amount = (decimal)row["Amount"],
                    CreatedAt = (DateTime)row["CreatedAt"]
                };
            }
        }

        public TransactionDto? GetById(int id)
        {
            var dt = _db.ExecuteQuery(
                @"SELECT Id, ReservationId, Type, Amount, CreatedAt
                  FROM Transactions WHERE Id=@Id",
                new SqlParameter("@Id", id));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new TransactionDto
            {
                Id = (int)row["Id"],
                ReservationId = (int)row["ReservationId"],
                Type = row["Type"].ToString()!,
                Amount = (decimal)row["Amount"],
                CreatedAt = (DateTime)row["CreatedAt"]
            };
        }

        public void CreateTransaction(TransactionDto transaction)
        {
            _db.ExecuteNonQuery(
                @"INSERT INTO Transactions (ReservationId, Type, Amount, CreatedAt)
                  VALUES (@ReservationId, @Type, @Amount, @CreatedAt)",
                new SqlParameter("@ReservationId", transaction.ReservationId),
                new SqlParameter("@Type", transaction.Type),
                new SqlParameter("@Amount", transaction.Amount),
                new SqlParameter("@CreatedAt", transaction.CreatedAt));
        }
    }
}
