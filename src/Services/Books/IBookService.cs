using LibraryAPI.src.Api.Dto;

namespace LibraryAPI.src.Services.Books
{
    public interface IBookService
    {
        Task<Guid> CreateBookAsync(CreateBookDTO dto, CancellationToken ct);
        Task DeleteBookAsync(Guid id);
        Task<BookDTO> GetBookById(Guid id);
        Task<IEnumerable<BookDTO>> ListBooksAsync(bool? availability, string? author);
        Task UpdateBookAsync(Guid id, CreateBookDTO dto);
    }
}