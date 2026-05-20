using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;
namespace AgainSecondExam.Module
{
    class AppDbContext : DbContext
    {
        public DbSet<Materials> Materials { get; set; }
        public DbSet<MaterialSuppliers> MaterialSuppliers { get; set; }
        public DbSet<MaterialType> MaterialType { get; set; }

        public DbSet<OrgType> OrgType { get; set; }
        public DbSet<ProductType> ProductType { get; set; }
        public DbSet<Suppliers> Suppliers { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source = AgainSecondExam.db");
            optionsBuilder.ConfigureWarnings(w =>
        w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Materials>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasOne(p => p.MaterialType).WithMany(p => p.Materials).HasForeignKey(p => p.TypeMaterialId);

            });
            modelBuilder.Entity<MaterialSuppliers>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasOne(p => p.Suppliers).WithMany(p => p.MaterialSuppliers).HasForeignKey(p => p.SupplierId);
                entity.HasOne(p => p.Materials).WithMany(p => p.MaterialSuppliers).HasForeignKey(p => p.MaterialId);

            });

        }

    }
}
