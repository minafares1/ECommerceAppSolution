using ECommerce.Domain.Contracts;
using ECommerce.InfraStructure.Idintity.Data;
using ECommerce.InfraStructure.Idintity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.InfraStructure.DataSeeding
{
    internal class IdentityDataSeeder : IDataSeeder
    {
        private readonly StoreIdentityDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataSeeder> _logger;

        public IdentityDataSeeder(StoreIdentityDbContext dbContext,
                         UserManager<ApplicationUser> userManager,
                         RoleManager<IdentityRole> roleManager,
                         ILogger<IdentityDataSeeder> logger)
        {
            _dbContext = dbContext;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigration = await _dbContext.Database.GetPendingMigrationsAsync(ct);
                if (pendingMigration.Any())
                {
                    await _dbContext.Database.MigrateAsync(ct);
                }

                if (!await _roleManager.Roles.AnyAsync(ct))
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                if (!await _userManager.Users.AnyAsync(ct))
                {
                    var admin = new ApplicationUser()
                    {
                        DisplayName = "Mina Fares",
                        FirstName = "Mina",
                        LastName = "Fares",
                        UserName = "MinaFares",
                        PhoneNumber = "01221948078",
                        Email = "minafares@gmail.com",

                    };
                    var result = await _userManager.CreateAsync(admin, "P@ssw0rd");
                    if (result.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(admin, "SuperAdmin");
                    }
                    else
                    {
                        var errors = string.Join(';', result.Errors.Select(e => e.Description));
                        _logger.LogWarning($"Cannot Seed Default Admin :: {errors}");
                    }


                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Identity Data Seeding Faile :: {ex.Message}");
                return;

            }
        }
    }
}
