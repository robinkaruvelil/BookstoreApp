using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BookstoreApp.Models;

namespace BookstoreApp.Data
{
    // ✅ Must inherit IdentityDbContext to support roles and users
    public class BookstoreContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public BookstoreContext(DbContextOptions<BookstoreContext> options)
            : base(options)
        { }

        public DbSet<Book> Books { get; set; } = null!;
    }
}
