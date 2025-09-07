using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Presistence.Data.Configurations
{
    public class BranchProductsConfigurations : IEntityTypeConfiguration<BranchProduct>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<BranchProduct> builder)
        {
            builder.HasIndex(bp => new {bp.BranchId,bp.ProductId}).IsUnique();

            builder.Property(bp => bp.Stock).IsRequired();
            // Relationships
            builder.HasOne(bp => bp.Branch)
                   .WithMany(b => b.BranchProducts)
                   .HasForeignKey(bp => bp.BranchId);
            builder.HasOne(bp => bp.Product)
                   .WithMany(p => p.BranchProducts)
                   .HasForeignKey(bp => bp.ProductId);

        }
    }
}
