using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Controllers
{
    [Authorize(Roles = Roles.Cliente)]
    public class MovimientoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MovimientoController(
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
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var cuenta = await _context.Cuentas
                .FirstOrDefaultAsync(
                    c => c.UsuarioId == usuario.Id);

            if (cuenta == null)
            {
                return NotFound();
            }

            var movimientos = await _context.Movimientos
                .Where(m => m.CuentaId == cuenta.Id)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();

            return View(movimientos);
        }
    }
}