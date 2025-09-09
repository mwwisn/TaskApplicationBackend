using Microsoft.EntityFrameworkCore;
using TaskAplication.Models;

namespace TaskAplication.Data
{
    public class UserDbbContext : DbContext
    {
        public UserDbbContext(DbContextOptions<UserDbbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
    }
}
