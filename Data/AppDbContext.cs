using Microsoft.EntityFrameworkCore;
using Project06.Models;

namespace Project06.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<FriendModel> Friends { get; set; }
    }
}
