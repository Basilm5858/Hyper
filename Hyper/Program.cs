using Hyper.Models;
using Hyper.Repo.Impelmantation;
using Hyper.Repo.Interfaces;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
using System;

namespace Hyper
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<My_AppContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IProduct, ProductRepo>();
            builder.Services.AddScoped<IUser, UserRepo>();
            builder.Services.AddScoped<IRawMaterial, RawMaterialRepo>();
            builder.Services.AddScoped<IProductMaterial, ProductMaterialRepo>();

            builder.Services.AddScoped<IProductionOrder, ProductionOrderRepo>();
            //builder.Services.AddScoped<Repo.Interfaces.IInventoryTransaction, Repo.Impelmantation.InventoryTransactionRepo>();
            var app = builder.Build();

            Rotativa.AspNetCore.RotativaConfiguration
    .Setup(app.Environment.WebRootPath, "Rotativa");

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Dashboard}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
