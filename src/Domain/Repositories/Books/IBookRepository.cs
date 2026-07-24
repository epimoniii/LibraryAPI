using LibraryAPI.src.Domain.Models;

namespace LibraryAPI.src.Domain.Repositories.Books
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> getAllBooksFilteredAsync(bool? availability = null, string? author = null);
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(Guid id);
        Task DeleteBookAsync(Guid id);
        Task UpdateBookAsync(Guid id, Book book);
        Task<Guid> AddBookAsync(Book book);
    }
}
