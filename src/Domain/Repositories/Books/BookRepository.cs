using LibraryAPI.src.Domain.Models;
using System.Data.Entity;

namespace LibraryAPI.src.Domain.Repositories.Books
{
    public class BookRepository : IBookRepository
    {
        private LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task AddBookAsync(Book book)
        {
            await this._context.Books.AddAsync(book);
            await this._context.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(Guid id)
        {
            var book = await this._context.Books.FirstOrDefaultAsync(x => x.Id == id);

            if (book != null)
            {
                this._context.Books.Remove(book);
                await this._context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await this._context.Books
                .Include(book => book.Loans)
                .ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(Guid id)
        {
            return await this._context.Books
                .Include(book => book.Loans)
                .FirstOrDefaultAsync(book => book.Id == id);
        }
    }
}
