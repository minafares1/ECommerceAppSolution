using ECommerce.InfraStructure.Idintity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.InfraStructure.Idintity.Data
{
    public class StoreIdentityDbContext : IdentityDbContext<ApplicationUser>
    {
        public StoreIdentityDbContext(DbContextOptions<StoreIdentityDbContext> options)
            : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ApplicationUser>().ToTable("Users");
            builder.Entity<IdentityRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<Address>().ToTable("Addresses");

            builder.Entity<ApplicationUser>(x =>
            {
                x.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
                x.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            });

            builder.Entity<Address>(x =>
            {
                x.Property(e => e.Street).IsRequired().HasMaxLength(200);
                x.Property(e => e.City).IsRequired().HasMaxLength(100);
                x.Property(e => e.Country).IsRequired().HasMaxLength(100);

            });

        }
    }
}
