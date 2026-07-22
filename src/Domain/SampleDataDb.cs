using LibraryAPI.src.Domain.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace LibraryAPI.src.Domain
{
    public static class SampleDataDb
    {
        public static void Seed(LibraryContext context)
        {
            var books = new List<Book> {
                new Book()
                {
                    Id = Guid.NewGuid(),
                    Title = "Radio whether try",
                    Author = "Kyle Kramer",
                    PublishedYear = 1901,
                    ISBN = "978-0-85925-227-0",
                    isAvailable = false,
                },
                new Book()
                {
                    Id = Guid.NewGuid(),
                    Title = "The idiot's guide to c++",
                    Author = "John Johnson",
                    PublishedYear = 2001,
                    ISBN = "333-0-842422-227-0",
                    isAvailable = true,
                },
                new Book()
                {
                    Id = Guid.NewGuid(),
                    Title = "How the world works",
                    Author = "Peter H. Borinson",
                    PublishedYear = 2003,
                    ISBN = "444-2-162562-643-5",
                    isAvailable = true,
                },
                new Book()
                {
                    Id = Guid.NewGuid(),
                    Title = "Global warming",
                    Author = "McNiel Jack",
                    PublishedYear = 1999,
                    ISBN = "846-6-843272-723-6",
                    isAvailable = false,
                },
            };

            var users = new List<User>
            {
                new User()
                {
                    Id = Guid.NewGuid(),
                    Name = "Jack",
                    Email = "jack@freemail.hu",
                    RegisteredDate = DateTime.Now,
                },
                new User()
                {
                    Id = Guid.NewGuid(),
                    Name = "Huge Bob",
                    Email = "BOB@gmail.hu",
                    RegisteredDate = DateTime.Now,
                },
                new User()
                {
                    Id = Guid.NewGuid(),
                    Name = "Michael",
                    Email = "michael1958@citromail.hu",
                    RegisteredDate = DateTime.Now,
                },
            };

            var loans = new List<Loan>
            {
                new Loan() { 
                    Id = Guid.NewGuid(),
                    BookId = books[0].Id,
                    UserId = users[0].Id,
                    LoanDate = DateTime.Now,
                    ReturnDate = null
                },
                new Loan() { 
                    Id = Guid.NewGuid(),
                    BookId = books[1].Id,
                    UserId = users[0].Id,
                    LoanDate = DateTime.Parse("2026-07-20"),
                    ReturnDate = DateTime.Now
                },
                new Loan() { 
                    Id = Guid.NewGuid(),
                    BookId = books[3].Id,
                    UserId = users[2].Id,
                    LoanDate = DateTime.Parse("2026-07-20"),
                    ReturnDate = null,
                }
            };

            context.Books.AddRange(books);
            context.Users.AddRange(users);
            context.Loans.AddRange(loans);
            context.SaveChanges();
        }

        public static void StartSeed(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
            SampleDataDb.Seed(context);
        }
    }

}
