using Microsoft.EntityFrameworkCore;
using BookStoreAPI.Models;  // <-- important, must match exactly

namespace BookStoreAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }
    }
}
