using AutoMapper;
using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Domain.Models;
using LibraryAPI.src.Domain.Repositories.Books;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryAPI.src.Services.Books
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMapper _mapper;

        public BookService(IBookRepository repository, IMapper mapper)
        {
            this._bookRepository = repository;
            this._mapper = mapper;
        }

        public async Task<Guid> CreateBookAsync(CreateBookDTO dto)
        {
            var book = new Book()
            {
                Title = dto.Title,
                Author = dto.Author,
                ISBN = dto.ISBN,
                PublishedYear = dto.PublishedYear,
                isAvailable = true
            };
            var id = await _bookRepository.AddBookAsync(book);
            return id;
        }

        public async Task<IEnumerable<BookDTO>> ListBooksAsync(bool? availability, string? author)
        {
            var books = await _bookRepository.getAllBooksFilteredAsync(availability, author);
            return _mapper.Map<IEnumerable<BookDTO>>(books);
        }

        public async Task<bool> UpdateBookAsync(Guid id, CreateBookDTO dto)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);

            if (book == null) return false;
            book.ISBN = dto.ISBN;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.Title = dto.Title;
            var result = await _bookRepository.UpdateBookAsync(id, book);
            return result;
        }

        public async Task<bool> DeleteBookAsync(Guid id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);

            if (book == null) return false;
            if (!book.isAvailable) return false;
            
            var result = await _bookRepository.DeleteBookAsync(id);
            return result;
        }

        public async Task<BookDTO> GetBookById(Guid id)
        {
            var book = await _bookRepository.GetBookByIdAsync(id);
            return _mapper.Map<BookDTO>(book);
        }
    }
}
