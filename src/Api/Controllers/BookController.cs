using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Services.Books;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.src.Api.Controllers
{
    [ApiController]
    [Route("api/books")]
    public class BookController : ControllerBase
    {
        private readonly IBookService bookService;

        public BookController(IBookService bookService)
        {
            this.bookService = bookService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<BookDTO>>> GetAll(
            [FromQuery] bool? availability,
            [FromQuery] string? author)
        {
            return Ok(await this.bookService.ListBooksAsync(availability, author));
        }

        [HttpGet("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<BookDTO>> GetByID(
            [FromRoute] Guid id) {
            var book = await this.bookService.GetBookById(id);
            if (book == null) { return NotFound();  }
            return Ok(book);
            
        }

        [HttpPut("{id:Guid}")] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] CreateBookDTO dto) 
        { 
            var resultOk = await this.bookService.UpdateBookAsync(id, dto);
            if (resultOk) return Ok();
            else return NotFound();
        }

        [HttpDelete("{id:Guid}")] 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Delete(
            [FromRoute] Guid id) 
        { 
            var resultOk = await this.bookService.DeleteBookAsync(id); 
            if (resultOk) return Ok();
            else return BadRequest();
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Guid>> Create(
            [FromBody] CreateBookDTO dto) 
        { 
            var guid = await this.bookService.CreateBookAsync(dto); 
            return Ok(guid);
        }
    }
}
