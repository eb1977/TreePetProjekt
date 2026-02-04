using Microsoft.EntityFrameworkCore;
using TreePetProjekt.Models;

namespace TreePetProjekt.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Node> Nodes => Set<Node>();

        public DataContext (DbContextOptions<DataContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Node>()
                .HasMany(x => x.Children)
                .WithOne(x => x.Parent)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
