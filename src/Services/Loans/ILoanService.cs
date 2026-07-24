using LibraryAPI.src.Api.Dto;

namespace LibraryAPI.src.Services.Loans
{
    public interface ILoanService
    {
        Task<bool> BorrowBook(Guid bookId, Guid userId);
        Task<bool> ReturnBook(Guid bookId, Guid userId);
        Task<IEnumerable<LoanDTO>> ListAllActiveLoans();
    }
}