using LibraryAPI.src.Domain.Models;

namespace LibraryAPI.src.Domain.Repositories.Loans
{
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<Loan?> GetLoanByIdAsync(Guid id);
        Task DeleteLoanAsync(Guid id);
        Task<Guid> AddLoanAsync(Loan loan);
        Task UpdateLoanAsync(Guid id, Loan loan);
    }
}
