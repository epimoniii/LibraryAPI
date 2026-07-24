namespace LibraryAPI.src.Api.Dto
{
    public record CreateBookDTO
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int PublishedYear { get; set; }
    }

    public record BookDTO
    {
        public Guid id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int PublishedYear { get; set; }
        public bool isAvailable { get; set; }
    }
}
