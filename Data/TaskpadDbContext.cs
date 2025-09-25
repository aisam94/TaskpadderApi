namespace TaskpadderApi.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TaskpadderApi.Configurations;
using TaskpadderApi.Models.Entities;

public class TaskpadDbContext(DbContextOptions<TaskpadDbContext> options, IOptions<DbConfigurations> dbConfig) : DbContext(options)
{
    public readonly string _connectionString = dbConfig.Value.ConnectionString;

    // add table item here
    public DbSet<TodoItem> Todos { get; set; }
    public DbSet<TodoList> TodoLists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // TodoItem
        modelBuilder.Entity<TodoItem>()
            .ToTable("todos")
            .HasKey(x => x.Id);

        // TodoList
        modelBuilder.Entity<TodoList>()
            .ToTable("todo_lists")
            .HasKey(x => x.Id);
    }
}