using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReservaCine.Data;
using ReservaCine.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ReservaCine.Controllers
{
    public class PreCarga : Controller
    {
        private readonly CineContext _context;
        private readonly UserManager<Persona> _userManager;
        private readonly RoleManager<Rol> _roleManager;

        private List<string> roles = new List<string>()
        {
            "Cliente",
            "Administrador",
            "Empleado",
            "Usuario"
        };

        public PreCarga(
            CineContext context,
            UserManager<Persona> userManager,
            RoleManager<Rol> roleManager

            )
        {
            this._context = context;
            this._userManager = userManager;
            this._roleManager = roleManager;

        }


        public IActionResult Seed()
        {

            CrearRoles().Wait();
            CrearAdmin().Wait();
            CrearEmpleados().Wait();
            CrearClientes().Wait();

            return RedirectToAction("Index", "Clientes", new {mensaje = "PreCarga realizada con exito" });
        }

        private async Task CrearAdmin()
        {
            
        }

        private async Task CrearEmpleados()
        {
            
        }

        private async Task CrearClientes()
        {
            Cliente cliente = new Cliente()
            {
               /* Nombre = "Pablo",
                Apellido = "Marmol",
                Dni = 22333444,
                FechaNacimiento = new DateTime(1977, 08, 08),
                Email = "pablo@ort.edu.ar",
                UserName = "pablo@ort.edu.ar",
                Fecha = new DateOnly(1978, 09, 09),
                Hora = new TimeOnly(22, 15),
                NumeroContribuyente = 20223334440*/
            };

            var resultadoCreate1 = await _userManager.CreateAsync(cliente, "Password1!");

            if (resultadoCreate1.Succeeded)
            {
                //agregarle el rol
                await _userManager.AddToRoleAsync(cliente, "Cliente");
            }

        }

        private async Task CrearRoles()
        {
            foreach (var rolName in roles)
            {
                if (!await _roleManager.RoleExistsAsync(rolName))
                {
                    await _roleManager.CreateAsync(new Rol(rolName));
                }
            }
        }
    }
}
