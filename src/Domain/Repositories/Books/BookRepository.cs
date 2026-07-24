using LibraryAPI.src.Domain.Models;
using Microsoft.DotNet.Scaffolding.Shared.T4Templating;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.src.Domain.Repositories.Books
{
    public class BookRepository : IBookRepository
    {
        private LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<Guid> AddBookAsync(Book book)
        {
            this._context.Books.Add(book);
            await this._context.SaveChangesAsync();
            return book.Id;
        }

        public async Task<bool> DeleteBookAsync(Guid id)
        {
            var book = await this._context.Books.SingleOrDefaultAsync(x => x.Id == id);

            if (book != null)
            {
                this._context.Books.Remove(book);
                await this._context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await this._context.Books
                .Include(book => book.Loans)
                .ToListAsync();
        }

        public async Task<IEnumerable<Book>> getAllBooksFilteredAsync(bool? availability = null, string? author = null)
        {
            IQueryable<Book> query = this._context.Books;

            if (availability.HasValue)
            {
                query = query.Where(b => b.isAvailable == availability.Value);
            }

            if (!string.IsNullOrWhiteSpace(author))
            {
                query = query.Where(b => b.Author.Contains(author));
            }

            return await query
                .Include(book => book.Loans)
                .ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(Guid id)
        {
            return await this._context.Books
                .Include(book => book.Loans)
                .SingleOrDefaultAsync(book => book.Id == id);
        }

        public async Task<bool> UpdateBookAsync(Guid id, Book book)
        {
            var b = await this._context.Books.SingleOrDefaultAsync(book => book.Id == id);
            
            if (b == null) { return false; }
            b.Title = book.Title;
            b.Author = book.Author;
            b.ISBN = book.ISBN;
            b.PublishedYear = book.PublishedYear;
            b.isAvailable = book.isAvailable;

            await this._context.SaveChangesAsync();
            return true;
        }
    }
}
