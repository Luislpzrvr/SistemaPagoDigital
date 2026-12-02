using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Controllers
{
    [Authorize(Roles = Roles.Cliente)]
    public class CuentaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CuentaController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cuenta = await _context.Cuentas
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.UsuarioId == usuario.Id);

            if (cuenta == null)
            {
                cuenta = new Cuenta
                {
                    UsuarioId = usuario.Id,
                    Saldo = 0,
                    FechaUltimaActualizacion = DateTime.Now
                };

                _context.Cuentas.Add(cuenta);
                await _context.SaveChangesAsync();

                cuenta = await _context.Cuentas
                    .Include(c => c.Usuario)
                    .FirstOrDefaultAsync(c => c.UsuarioId == usuario.Id);
            }

            return View(cuenta);
        }
    }
}