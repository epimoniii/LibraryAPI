
using LibraryAPI.src.Domain;
using LibraryAPI.src.Domain.Repositories.Users;
using LibraryAPI.src.Domain.Repositories.Loans;
using LibraryAPI.src.Domain.Repositories.Books;
using Microsoft.EntityFrameworkCore;
using LibraryAPI.src.Domain.Models;
using LibraryAPI.src.Api.Dto;
using LibraryAPI.src.Services.Books;
using LibraryAPI.src.Services.Users;
using LibraryAPI.src.Services.Loans;

namespace LibraryAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();

            builder.Services.AddDbContext<LibraryContext>(options => {
                options.UseInMemoryDatabase("InMemory");
            });

            builder.Services.AddScoped<IBookRepository, BookRepository>();
            builder.Services.AddScoped<ILoanRepository, LoanRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();

            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.CreateMap<Book, BookDTO>();
                cfg.CreateMap<Book, CreateBookDTO>();

                cfg.CreateMap<User, UserDTO>();
                cfg.CreateMap<User, CreateUserDTO>();

                cfg.CreateMap<Loan, LoanDTO>();
                cfg.CreateMap<Loan, CreateLoanDTO>();
            });

            builder.Services.AddScoped<IBookService, BookService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ILoanService, LoanService>();

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            app.StartSeed();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
