using LibraryAPI.src.Domain.Models;
using System.Data.Entity;

namespace LibraryAPI.src.Domain.Repositories.Loans
{
    public class LoanRepository : ILoanRepository
    {
        private LibraryContext _context;

        public LoanRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task AddLoanAsync(Loan loan)
        {
            this._context.Loans.Add(loan);
            await this._context.SaveChangesAsync();
        }

        public async Task DeleteLoanAsync(Guid id)
        {
            var loan = await this._context.Loans.SingleOrDefaultAsync(loan => loan.Id == id);

            if (loan != null)
            {
                this._context.Loans.Remove(loan);
                await this._context.SaveChangesAsync(true);
            }
        }

        public async Task<IEnumerable<Loan>> GetAllLoansAsync()
        {
            return await this._context.Loans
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
    }
}
