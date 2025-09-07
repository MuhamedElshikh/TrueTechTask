using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using Domain.Models.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;
using Presistence.Identity;


namespace Presistence
{
    public class DbInitialzer : IDbInitialzer
    {
        private readonly TrueTechTaskDbContext _context;
        private readonly TrueTechIdentity _TrueIdentityDbContext;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;


        public DbInitialzer(
           TrueTechTaskDbContext context,
           TrueTechIdentity TrueIdentityDbContext,
           UserManager<AppUser> userManager,
           RoleManager<AppRole> roleManager
           )
        {
            _context = context;
            _TrueIdentityDbContext = TrueIdentityDbContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task InitialzeAsync()
        {
            if (_context.Database.GetPendingMigrations().Any())
            {
                await _context.Database.MigrateAsync();
            }

            if (!_context.Products.Any())
            {

                // Read the JSON file containing the product types data
                //..\Infrastructure\Presistence\Data\Seeding\types.json
                var ProductsData = await File.ReadAllTextAsync(@"..\Presistence\Data\Seeding\products.json");

                // Deserialize the JSON data into a list of ProductType objects
                var products = JsonSerializer.Deserialize<List<Product>>(ProductsData);
                if (products is not null && products.Any())
                {
                    // Add the product types to the database context
                    await _context.Products.AddRangeAsync(products);
                    await _context.SaveChangesAsync();
                }
            }
            
            if (!_context.Branches.Any())
            {

                // Read the JSON file containing the product types data
                //..\Infrastructure\Presistence\Data\Seeding\types.json
                var BranchData = await File.ReadAllTextAsync(@"..\Presistence\Data\Seeding\branches.json");

                // Deserialize the JSON data into a list of ProductType objects
                var Branch = JsonSerializer.Deserialize<List<Branches>>(BranchData);
                if (Branch is not null && Branch.Any())
                {
                    // Add the product types to the database context
                    await _context.Branches.AddRangeAsync(Branch);
                    await _context.SaveChangesAsync();
                }
            }
            if (!_context.BranchProducts.Any())
            {

               
                var branchProductsData = await File.ReadAllTextAsync(@"..\Presistence\Data\Seeding\branchProducts.json");

                
                var branchProducts = JsonSerializer.Deserialize<List<BranchProduct>>(branchProductsData);
                if (branchProducts is not null && branchProducts.Any())
                {
                    // Add the product types to the database context
                    await _context.BranchProducts.AddRangeAsync(branchProducts);
                    await _context.SaveChangesAsync();
                }
            }


        }

        public async Task InitialzeIdentityAsync()
        {
            if (_TrueIdentityDbContext.Database.GetPendingMigrations().Any())
            {
                await _TrueIdentityDbContext.Database.MigrateAsync();
            }

            if (!_roleManager.Roles.Any())
            {
                await _roleManager.CreateAsync(new AppRole()
                {
                    Name = "Admin",
                });
                await _roleManager.CreateAsync(new AppRole()
                {
                    Name = "Custmor",
                });
            }
            if (!_userManager.Users.Any())
            {
                var AdminUser = new AppUser()
                {
                    DisplayName = "Admin",
                    Email = "Admin@gmail.com",
                    UserName = "Admin",
                    PhoneNumber = "1234567890",
                };
                await _userManager.CreateAsync(AdminUser, "Pa$$w0rd");
                await _userManager.AddToRoleAsync(AdminUser, "Admin");

            }

        }
    }
}
