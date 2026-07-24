using LibraryAPI.src.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.src.Domain.Repositories.Loans
{
    public class LoanRepository : ILoanRepository
    {
        private LibraryContext _context;

        public LoanRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<Guid> AddLoanAsync(Loan loan)
        {
            this._context.Loans.Add(loan);
            await this._context.SaveChangesAsync();
            return loan.Id;
        }

        public async Task<bool> DeleteLoanAsync(Guid id)
        {
            var loan = await this._context.Loans.SingleOrDefaultAsync(loan => loan.Id == id);

            if (loan != null)
            {
                this._context.Loans.Remove(loan);
                await this._context.SaveChangesAsync(true);
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Loan>> GetAllLoansAsync()
        {
            return await this._context.Loans
                .Include(loan => loan.Book)
                .Include(loan => loan.User)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetActiveLoansAsync()
        {
            return await this._context.Loans
                .Where(loan => loan.ReturnDate == null)
                .Include(loan => loan.Book)
                .Include(loan => loan.User)
                .ToListAsync();
        }

        public async Task<Loan?> GetLoanByIdAsync(Guid id)
        {
            return await this._context.Loans
                .Include(loan => loan.Book)
                .Include(loan => loan.User)
                .SingleOrDefaultAsync(loan => loan.Id == id);
        }

        public async Task<Loan?> GetActiveLoanByBookIdAsync(Guid bookId)
        {
            return await this._context.Loans
                .Where(loan => loan.BookId == bookId)
                .Where(loan => loan.ReturnDate == null)
                .Include(loan => loan.Book)
                .Include(loan => loan.User)
                .SingleOrDefaultAsync();
        }


        public async Task<bool> UpdateLoanAsync(Guid id, Loan loan)
        {
            var l = await this._context.Loans.SingleOrDefaultAsync(loan => loan.Id == id);

            if (l == null) return false;

            l.LoanDate = loan.LoanDate;
            l.ReturnDate = loan.ReturnDate;
            l.UserId = loan.UserId;
            l.BookId = loan.BookId;

            await this._context.SaveChangesAsync();
            return true;
        }
    }
}
