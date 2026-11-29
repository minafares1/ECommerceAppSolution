using ECommerce.Domain.Contracts;
using ECommerce.InfraStructure.DATA;
using ECommerce.InfraStructure.DataSeeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.InfraStructure
{
    public static class InfraStructureServiceRegisteration
    {
        public static IServiceCollection AddInfraStructureService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });


            services.AddScoped<IDataSeeder, CatalogDataSeeder>();
            //services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>()
            return services;
        }
    }
}
