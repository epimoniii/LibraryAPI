namespace LibraryAPI.src.Api.Dto
{
    public record CreateLoanDTO
    {
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
    }

    public record LoanDTO
    {
        public Guid id { get; set; }
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
