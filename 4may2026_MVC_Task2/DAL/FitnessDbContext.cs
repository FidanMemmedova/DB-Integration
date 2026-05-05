using _4may2026_MVC_Task2.Models;
using Microsoft.EntityFrameworkCore;

namespace _4may2026_MVC_Task2.DAL
{
    public class FitnessDbContext : DbContext
    {
        public FitnessDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Trainer> trainers { get; set; }
    }
}
