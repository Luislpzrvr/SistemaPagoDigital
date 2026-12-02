using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Data;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Controllers
{
    [Authorize(Roles = Roles.Conductor)]
    public class CobroController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CobroController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var usuario =
                await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var cobros = await _context.Cobros
                .Where(c => c.ConductorId == usuario.Id)
                .OrderByDescending(c => c.FechaCreacion)
                .ToListAsync();

            return View(cobros);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            decimal monto,
            string descripcion)
        {
            if (monto <= 0)
            {
                ModelState.AddModelError(
                    "",
                    "Monto inválido.");

                return View();
            }

            var usuario =
                await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var random = new Random();

            string codigo =
                random.Next(100000, 999999)
                    .ToString();

            var cobro = new Cobro
            {
                ConductorId = usuario.Id,
                Monto = monto,
                Descripcion = descripcion,
                CodigoVerificacion = codigo,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddMinutes(5),
                Estado = "Pendiente"
            };

            _context.Cobros.Add(cobro);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Validar(int id)
        {
            var usuario =
                await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            var cobro = await _context.Cobros
                .FirstOrDefaultAsync(
                    c => c.Id == id &&
                         c.ConductorId == usuario.Id);

            if (cobro == null)
            {
                return NotFound();
            }

            if (cobro.Estado != "Pagado")
            {
                return RedirectToAction(
                    nameof(Index));
            }

            cobro.Estado = "Validado";

            var pago = await _context.Pagos
                .FirstOrDefaultAsync(
                    p => p.CobroId == cobro.Id);

            if (pago != null)
            {
                pago.ValidadoPorConductor = true;
                pago.FechaValidacion = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Pago validado correctamente.";

            return RedirectToAction(
                nameof(Index));
        }
    }
}