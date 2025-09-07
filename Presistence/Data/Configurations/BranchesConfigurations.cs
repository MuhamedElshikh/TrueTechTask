using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Presistence.Data.Configurations
{
    public class BranchesConfigurations : IEntityTypeConfiguration<Branches>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Branches> builder)
        {
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Location).HasMaxLength(200);
            // Relationships
            builder.HasMany(b => b.BranchProducts)
                   .WithOne(bp => bp.Branch)
                   .HasForeignKey(bp => bp.BranchId);
            builder.HasMany(b => b.Orders)
                   .WithOne(o => o.Branch)
                   .HasForeignKey(o => o.BranchId);
        }
    }
}
