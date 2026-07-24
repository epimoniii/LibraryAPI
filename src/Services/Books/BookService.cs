using AutoMapper;
using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Domain.Models;
using LibraryAPI.src.Domain.Repositories.Books;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryAPI.src.Services.Books
{
    public class BookService : IBookService
    {
        private readonly IBookRepository repository;
        private readonly IMapper mapper;
        private readonly ILogger<BookService> logger;

        public BookService(IBookRepository repository, IMapper mapper, ILogger<BookService> logger)
        {
            this.repository = repository;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<Guid> CreateBookAsync(CreateBookDTO dto, CancellationToken ct)
        {
            var book = mapper.Map<Book>(dto);
            var id = await repository.AddBookAsync(book);
            return id;
        }

        public async Task<IEnumerable<BookDTO>> ListBooksAsync(bool? availability, string? author)
        {
            var books = await repository.getAllBooksFilteredAsync(availability, author);
            return mapper.Map<IEnumerable<BookDTO>>(books);
        }

        public async Task UpdateBookAsync(Guid id, CreateBookDTO dto)
        {
            var book = await repository.GetBookByIdAsync(id) ?? throw new KeyNotFoundException();
            book.ISBN = dto.ISBN;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.Title = dto.Title;
            await repository.UpdateBookAsync(id, book);
        }

        public async Task DeleteBookAsync(Guid id)
        {
            var book = await repository.GetBookByIdAsync(id) ?? throw new KeyNotFoundException();

            if (book.isAvailable)
            {
                await repository.DeleteBookAsync(id);
            } else
            {
                throw new InvalidOperationException();
            }
        }

        public async Task<BookDTO> GetBookById(Guid id)
        {
            var book = await repository.GetBookByIdAsync(id);
            return mapper.Map<BookDTO>(book);
        }
    }
}
