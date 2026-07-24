using AutoMapper;
using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Domain;
using LibraryAPI.src.Domain.Repositories.Books;
using LibraryAPI.src.Domain.Repositories.Loans;

namespace LibraryAPI.src.Services.Loans
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public LoanService(IMapper mapper, ILoanRepository loanRepository, IBookRepository bookRepository)
        {
            this._mapper = mapper;
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
        }

        public async Task<bool> BorrowBook(Guid bookId, Guid userId)
        {
            var active_loan = await _loanRepository.GetActiveLoanByBookIdAsync(bookId);

            if (active_loan != null) { return false; }

            var book = await _bookRepository.GetBookByIdAsync(bookId);
            if (book == null) { return false; }

            var loan = new Loan()
            {
                BookId = bookId,
                UserId = userId,
                LoanDate = DateTime.Now,
            };


            book.isAvailable = false;
            await _loanRepository.AddLoanAsync(loan);
            var result = await _bookRepository.UpdateBookAsync(book.Id, book);
            return result;
        }

        public async Task<bool> ReturnBook(Guid bookId, Guid userId)
        {
            var active_loan = await _loanRepository.GetActiveLoanByBookIdAsync(bookId);
            if (active_loan == null) { return false; }
            var book = active_loan.Book;
            book.isAvailable = true;

            active_loan.ReturnDate = DateTime.Now;
            await _loanRepository.UpdateLoanAsync(active_loan.Id, active_loan);

            var result = await _bookRepository.UpdateBookAsync(book.Id, book);
            return result;
        }

        public async Task<IEnumerable<LoanDTO>> ListAllActiveLoans()
        {
            var loans = await _loanRepository.GetActiveLoansAsync();
            return _mapper.Map<IEnumerable<LoanDTO>>(loans);
        }
    }
}
