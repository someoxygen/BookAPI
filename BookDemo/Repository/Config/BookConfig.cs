using BookDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookDemo.Repository.Config
{
    public class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.HasData(
                new Book { Id = 1, Title = "The Great Gatsby", Price = 10.99M },
                new Book { Id = 2, Title = "To Kill a Mockingbird", Price = 7.99M },
                new Book { Id = 3, Title = "1984", Price = 8.99M },
                new Book { Id = 4, Title = "Pride and Prejudice", Price = 9.99M },
                new Book { Id = 5, Title = "The Catcher in the Rye", Price = 6.99M },
                new Book { Id = 6, Title = "The Hobbit", Price = 12.99M },
                new Book { Id = 7, Title = "Fahrenheit 451", Price = 11.99M }
            );
        }
    }
}
