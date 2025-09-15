using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TaskpadderApi.Configurations;
using TaskpadderApi.Models.Entities;

namespace TaskpadderApi.Data
{
    public class TaskpadDbContext(DbContextOptions<TaskpadDbContext> options, IOptions<DbConfigurations> dbConfig) : DbContext(options)
    {
        public readonly string _connectionString = dbConfig.Value.ConnectionString;

        public DbSet<TodoItem> Todos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TodoItem>().ToTable("todos").HasKey(x => x.Id);
        }
    }
}