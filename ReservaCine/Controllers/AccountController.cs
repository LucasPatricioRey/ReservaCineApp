using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ReservaCine.Models;
using ReservaCine.ViewModels;
using System.Threading.Tasks;

namespace ReservaCine.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Persona> _userManager;
        private readonly SignInManager<Persona> _signInManager;
        public AccountController(UserManager<Persona> userManager, SignInManager<Persona> signInManager)
        {
            this._userManager = userManager;
            this._signInManager = signInManager;
        }

        public IActionResult Registrar()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Registrar(RegistroUsuario viewModel)
        {

            if (ModelState.IsValid)
            {
                //queremos registrar
                Cliente clienteNuevo = new Cliente();
                clienteNuevo.Email = viewModel.Email;
                clienteNuevo.UserName = viewModel.Email;

                var resultadCreate = await _userManager.CreateAsync(clienteNuevo, viewModel.Password);

                if (resultadCreate.Succeeded)
                {
                    //si está ok, sigo 

                    //await _userManager.AddToRoleAsync(clienteNuevo, "Cliente");

                    //iniciamos sesión con elusuario.
                    await _signInManager.SignInAsync(clienteNuevo, isPersistent: false);

                    //defino a donde lo quiero enviar al usuario.
                    return RedirectToAction("Edit", "Clientes", new { id = clienteNuevo.Id });
                }
                //se presento un error lo manejo.
                //ModelState.AddModelError("Password","Password no válida");
                foreach (var error in resultadCreate.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

            }

            return View(viewModel);
        }


        /*public async Task<IActionResult> CerrarSesion()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
        */
        public IActionResult IniciarSesion()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> IniciarSesion(Login viewModel)
        {

            if (ModelState.IsValid)
            {
                var resultadoInicioSesion = await _signInManager.PasswordSignInAsync(viewModel.Email, viewModel.Password, viewModel.Recordame, false);

                if (resultadoInicioSesion.Succeeded)
                {

                    if (User.IsInRole("Cliente")) { return RedirectToAction("Index", "Clientes"); }

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Inicio de sesión inválido.");
            }
            return View(viewModel);
        }
    }
}
