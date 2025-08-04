using Microsoft.EntityFrameworkCore;
using Tasky.Models;
namespace Tasky.Data
{
    public class TaskyDbContext : DbContext
    {
        public DbSet<TaskModel> Tasks { get; set; }

        public TaskyDbContext(DbContextOptions<TaskyDbContext> options) : base(options) { }
    }
}