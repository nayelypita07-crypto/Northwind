using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace NorthwindWeb.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private const string RolAdmin = "Administrador";

        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var model = new List<(IdentityUser User, IList<string> Roles)>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                model.Add((user, roles));
            }

            ViewBag.AllRoles = _roleManager.Roles.Select(r => r.Name).OrderBy(r => r).ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarRol(string userId, string rol)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            if (!await _roleManager.RoleExistsAsync(rol))
                return BadRequest("Rol no existe.");

            if (!await _userManager.IsInRoleAsync(user, rol))
            {
                var result = await _userManager.AddToRoleAsync(user, rol);
                if (result.Succeeded)
                {
                    await _userManager.UpdateSecurityStampAsync(user);
                    TempData["Mensaje"] = $"Rol {rol} asignado a {user.Email}.";
                }
                else
                {
                    TempData["Error"] = string.Join("; ", result.Errors.Select(e => e.Description));
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuitarRol(string userId, string rol)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            if (!await _userManager.IsInRoleAsync(user, rol))
                return RedirectToAction(nameof(Index));

            if (rol == RolAdmin)
            {
                if (user.Id == _userManager.GetUserId(User))
                {
                    TempData["Error"] = "No puede retirarse a sí mismo el rol de Administrador.";
                    return RedirectToAction(nameof(Index));
                }

                var administradores = await _userManager.GetUsersInRoleAsync(RolAdmin);
                if (administradores.Count <= 1)
                {
                    TempData["Error"] = "Debe existir al menos un Administrador en el sistema.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var resultado = await _userManager.RemoveFromRoleAsync(user, rol);
            if (resultado.Succeeded)
            {
                await _userManager.UpdateSecurityStampAsync(user);
                TempData["Mensaje"] = $"Rol {rol} retirado de {user.Email}.";
            }
            else
            {
                TempData["Error"] = string.Join("; ", resultado.Errors.Select(e => e.Description));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
