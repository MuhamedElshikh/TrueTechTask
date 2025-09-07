using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Presistence.Data
{
    public class TrueTechTaskDbContext : DbContext
    {
        public DbSet<Branches> Branches { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<BranchProduct> BranchProducts { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderAddress> OrderAddresses { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }
        public TrueTechTaskDbContext(DbContextOptions<TrueTechTaskDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyReference).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
