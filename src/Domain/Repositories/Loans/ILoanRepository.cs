using LibraryAPI.src.Domain.Models;

namespace LibraryAPI.src.Domain.Repositories.Loans
{
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<Loan?> GetLoanByIdAsync(Guid id);
        Task DeleteLoanAsync(Guid id);
        Task AddLoanAsync(Loan loan);
    }
}
