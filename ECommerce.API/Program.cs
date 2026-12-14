
using ECommerce.API.Extensions;
using ECommerce.Domain.Contracts;
using ECommerce.InfraStructure;
using ECommerce.Application;
using ECommerce.Application.Profiles;
using Microsoft.Extensions.FileProviders;
using ECommerce.InfraStructure.Idintity.Entities;
using Microsoft.AspNetCore.Identity;
using ECommerce.InfraStructure.Idintity.Data;
using ECommerce.InfraStructure.IdentityTokenServices;

namespace ECommerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //Infra layer Registeration
            builder.Services.AddInfraStructureService(builder.Configuration);
            // Application layer Registeration
            builder.Services.AddApplicationServices();





            //Url Settings registration
            builder.Services.Configure<UrlSettings>(builder.Configuration.GetSection("UrlSettings"));
            builder.Services.Configure<JWTSettings>(builder.Configuration.GetSection("JWT"));

            //builder.Services.AddIdentity<ApplicationUser, IdentityRole>();

            builder.Services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();





            var app = builder.Build();

            await app.SeedAndMigrateDataAsync();



            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles(new StaticFileOptions()
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "Files")),
                RequestPath = "/Files"
            });

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
