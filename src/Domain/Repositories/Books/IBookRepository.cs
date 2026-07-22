using LibraryAPI.src.Domain.Models;

namespace LibraryAPI.src.Domain.Repositories.Books
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(Guid id);
        Task DeleteBookAsync(Guid id);
        Task AddBookAsync(Book book);
    }
}
