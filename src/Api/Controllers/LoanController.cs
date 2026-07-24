using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Services.Loans;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.src.Api.Controllers
{
    [ApiController]
    [Route("api/loans")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanService _loanService;

        public LoanController(ILoanService loanService)
        {
            _loanService = loanService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<LoanDTO>>> GetAll()
        {
            var loans = await _loanService.ListAllActiveLoans();
            return Ok(loans);
        }

        [HttpPost("borrow")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> BorrowBook(
            [FromBody] CreateLoanDTO dto)
        {
            var resultOk = await _loanService.BorrowBook(dto.BookId, dto.UserId);
            if (resultOk) return Ok();
            else return BadRequest();
        }

        [HttpPost("return")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> ReturnBook(
            [FromBody] CreateLoanDTO dto)
        {
            var resultOk = await _loanService.ReturnBook(dto.BookId, dto.UserId);
            if (resultOk) return Ok();
            else return BadRequest();
        }
    }
}
