namespace LibraryAPI.src.Api.Dto
{
    public record CreateUserDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public record UserDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime RegisteredDate { get; set; }
    }
}
