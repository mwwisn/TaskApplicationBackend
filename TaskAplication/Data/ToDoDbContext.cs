using Microsoft.EntityFrameworkCore;
using TaskAplication.Models;

namespace TaskAplication.Data
{
    public class ToDoDbContext : DbContext
    {
        public ToDoDbContext(DbContextOptions<ToDoDbContext> options) : base(options)
        {

        }

        public DbSet<ToDoItem> TodoItems { get; set; }
    }
}
