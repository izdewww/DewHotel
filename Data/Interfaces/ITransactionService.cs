using DewHotel4.Data.DTOs;

namespace DewHotel4.Data.Interfaces
{
    public interface ITransactionService
    {
        IEnumerable<TransactionDto> GetAllTransactions();
        TransactionDto? GetById(int id);
        void CreateTransaction(TransactionDto transaction);
    }
}
