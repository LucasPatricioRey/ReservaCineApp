using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ReservaCine.Data;
using ReservaCine.Models;

namespace ReservaCine
{
    public static class Startup
    {
        public static WebApplication InicializarApp(string[] args )
        {
            //Crear una nueva instancia de nuestro servidor Web
            var builder = WebApplication.CreateBuilder(args);
            ConfigureServices(builder); //Lo configuramos, con sus respectivos servicios

            var app = builder.Build(); //Sobre esta app, configuraremos luego los middleware
            Configure(app); //configuramos los middleware

            return app; //retornamos la app ya inicializada
        }

        private static void ConfigureServices(WebApplicationBuilder builder)
        {

            //builder.Services.AddDbContext<CineContext>(option => option.UseInMemoryDatabase("CineDb"));
            builder.Services.AddDbContext<CineContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("CineDB")));

            builder.Services.AddIdentity<Persona, Rol>().AddEntityFrameworkStores<CineContext>();

            builder.Services.Configure<IdentityOptions>(opciones =>
            {
                opciones.Password.RequireNonAlphanumeric = false;
                opciones.Password.RequireLowercase = false;
                opciones.Password.RequireUppercase = false;
                opciones.Password.RequireDigit = false;
                opciones.Password.RequiredLength = 5;
            }
            );

            // Password por defecto en pre-carga = Password1!

            // Configuraciones por defecto para Password:
            /*
            opciones.Password.RequireNonAlphanumeric = true;
            opciones.Password.RequireLowercase = true;
            opciones.Password.RequireUppercase = true;
            opciones.Password.RequireDigit = true;
            opciones.Password.RequiredLength = 6;
            */

            builder.Services.AddControllersWithViews();
        }
        private static void Configure(WebApplication app)
        {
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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        }
    }
}
