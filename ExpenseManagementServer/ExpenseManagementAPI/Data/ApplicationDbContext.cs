using Microsoft.EntityFrameworkCore;
using ExpenseManagementAPI.Models;

namespace ExpenseManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<User> Users { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BudgetRequest> BudgetRequests { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Food", Description = "Food and dining expenses", IsActive = true },
                new Category { CategoryId = 2, Name = "Travel", Description = "Transportation and travel expenses", IsActive = true },
                new Category { CategoryId = 3, Name = "Utilities", Description = "Utility bills and services", IsActive = true },
                new Category { CategoryId = 4, Name = "Entertainment", Description = "Entertainment and recreation", IsActive = true },
                new Category { CategoryId = 5, Name = "Healthcare", Description = "Medical and healthcare expenses", IsActive = true },
                new Category { CategoryId = 6, Name = "Office Supplies", Description = "Office supplies and equipment", IsActive = true },
                new Category { CategoryId = 7, Name = "Other", Description = "Miscellaneous expenses", IsActive = true }
            );
            
            // Configure relationships
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.User)
                .WithMany(u => u.Expenses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.Category)
                .WithMany(c => c.Expenses)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
