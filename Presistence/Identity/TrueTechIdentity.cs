using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace Presistence.Identity
{
    public class TrueTechIdentity(DbContextOptions<TrueTechIdentity> options) : IdentityDbContext<AppUser,AppRole,Guid> (options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
            builder.Entity<AppUser>().HasIndex(u => u.NormalizedEmail).IsUnique();
            builder.Entity<AppUser>().ToTable("Users");
            builder.Entity<AppRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            builder.Entity<IdentityUserRole<Guid>>()
            .HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(ur => ur.UserId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<IdentityUserRole<Guid>>()
                .HasOne<AppRole>()
                .WithMany()
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
