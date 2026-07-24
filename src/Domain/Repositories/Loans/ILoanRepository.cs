using LibraryAPI.src.Domain.Models;

namespace LibraryAPI.src.Domain.Repositories.Loans
{
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<Loan?> GetLoanByIdAsync(Guid id);
        Task<bool> DeleteLoanAsync(Guid id);
        Task<Guid> AddLoanAsync(Loan loan);
        Task<bool> UpdateLoanAsync(Guid id, Loan loan);
        Task<Loan?> GetActiveLoanByBookIdAsync(Guid bookId);
        Task<IEnumerable<Loan>> GetActiveLoansAsync();
    }
}
