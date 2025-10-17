using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReservaCine.Data;
using ReservaCine.Models;

namespace ReservaCine.Controllers
{
    public class ClientesController : Controller
    {
        private readonly CineContext _context;

        public ClientesController(CineContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Clientes.ToListAsync());
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UserName,Nombre,Apellido,DNI,Telefonos,Direccion,FechaAlta,Email")] Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UserName,Nombre,Apellido,DNI,Telefonos,Direccion,Email")] Cliente cliente)
        {
            if (id != cliente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var clienteEnDB = _context.Clientes.Find(cliente.Id);
                    if (clienteEnDB != null)
                    {
                        clienteEnDB.UserName = cliente.UserName;
                        clienteEnDB.Nombre = cliente.Nombre;
                        clienteEnDB.Apellido = cliente.Apellido;
                        clienteEnDB.DNI = cliente.DNI;
                        clienteEnDB.Telefonos = cliente.Telefonos;
                        clienteEnDB.Direccion = cliente.Direccion;
                        clienteEnDB.Email = cliente.Email;

                        if (!ActualizarEmail(cliente, clienteEnDB))
                        {
                            ModelState.AddModelError("Email", "El correo electrónico ya está en uso.");
                            return View(cliente);
                        }

                        _context.Update(clienteEnDB);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        private bool ActualizarEmail(Cliente cltForm, Cliente cltDb)
        {
            bool resultado = true;
            try
            {
                if (!cltDb.NormalizedEmail.Equals(cltForm.Email.ToUpper()))
                {
                    // si no son iguales - tengo que procesar
                    // verifico si ya existe el email
                    if (ExistEmail(cltForm.Email))
                    {
                        // si existe, no puede ser actualizado.
                        resultado = false;
                    }
                    else
                    {
                        // como no existe, puedo actualizar.
                        cltDb.Email = cltForm.Email;
                        cltDb.NormalizedEmail = cltForm.Email.ToUpper();
                        cltDb.UserName = cltForm.Email;
                        cltDb.NormalizedUserName = cltForm.NormalizedEmail;
                    }
                }
                else
                {
                    // son iguales, No actualicé pero está actualizado.
                }
            }
            catch
            {
                resultado = false;
            }

            return resultado;
        }

        private bool ExistEmail(string email)
        {
            return _context.Personas.Any(p => p.NormalizedEmail == email.ToUpper());
        }


        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }
    }
}
