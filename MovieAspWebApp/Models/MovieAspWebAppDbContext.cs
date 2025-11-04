using Microsoft.EntityFrameworkCore;

namespace MovieAspWebApp.Models
{
    public class MovieAspWebAppDbContext : DbContext
    {
        // Évite l'avertissement de nullabilité avec "= null!"
        public DbSet<Expense> Expenses { get; set; } = null!;

        public MovieAspWebAppDbContext(DbContextOptions<MovieAspWebAppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Exemple de config fine (adapte selon ta classe Expense)
            modelBuilder.Entity<Expense>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).ValueGeneratedOnAdd();
                // e.Property(x => x.Label).HasMaxLength(200).IsRequired();
                // e.Property(x => x.Amount).HasColumnType("decimal(10,2)");
                // e.Property(x => x.SpentAt).HasColumnType("datetime");
                e.ToTable("expenses");
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
