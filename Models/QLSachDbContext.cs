using Microsoft.EntityFrameworkCore;

namespace QLSach_ASM5.Models
{
    public class QLSachDbContext : DbContext
    {
        public DbSet<LoaiSach> LoaiSachs { get; set; } = null!;
        public DbSet<Sach> Sachs { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=localhost;Database=QLSach;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LoaiSach>().ToTable("LoaiSach");
            modelBuilder.Entity<Sach>().ToTable("Sach");
        }
    }
}
