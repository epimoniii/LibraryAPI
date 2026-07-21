using LibraryAPI.src.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.src.Domain
{
    public class LibraryContext: DbContext
    {
        protected LibraryContext()
        {
        }

        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Loan> Loans { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}
