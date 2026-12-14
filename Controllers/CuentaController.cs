using System.Security.Claims;
using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Models;
using EcoRAEE_UAC.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Controllers
{
    public class CuentaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CuentaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var hash = DbInitializer.HashPassword(model.Password);
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == model.Correo.Trim().ToLower() && u.PasswordHash == hash && u.Activo);

            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos. Verifique sus credenciales.");
                return View(model);
            }

            await IniciarSesionCookie(usuario, model.Recordarme);
            TempData["Success"] = $"¡Bienvenido(a), {usuario.NombreCompleto}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AccesoRapido(string rol)
        {
            var correoDemo = rol switch
            {
                RolesSistema.ComisionRSU => "rsu@uandina.edu.pe",
                RolesSistema.Docente => "docente@uandina.edu.pe",
                RolesSistema.Estudiante => "estudiante@uandina.edu.pe",
                RolesSistema.Ciudadano => "ciudadano@eco.pe",
                _ => "estudiante@uandina.edu.pe"
            };

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correoDemo && u.Activo);
            if (usuario == null)
            {
                TempData["Error"] = "No se encontró el perfil de demostración en la base de datos.";
                return RedirectToAction(nameof(Login));
            }

            await IniciarSesionCookie(usuario, false);
            TempData["Success"] = $"Sesión iniciada como {RolesSistema.ObtenerEtiqueta(usuario.Rol)} ({usuario.NombreCompleto}).";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Registro()
        {
            return View(new RegistroViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var correoNorm = model.Correo.Trim().ToLower();
            if (await _context.Usuarios.AnyAsync(u => u.Correo == correoNorm))
            {
                ModelState.AddModelError("Correo", "Este correo electrónico ya está registrado.");
                return View(model);
            }

            var rolesPermitidos = new[] { RolesSistema.Estudiante, RolesSistema.Docente, RolesSistema.Ciudadano };
            var rolAsignado = rolesPermitidos.Contains(model.Rol) ? model.Rol : RolesSistema.Ciudadano;

            var usuario = new Usuario
            {
                NombreCompleto = model.NombreCompleto.Trim(),
                Correo = correoNorm,
                PasswordHash = DbInitializer.HashPassword(model.Password),
                Rol = rolAsignado,
                Activo = true
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            await IniciarSesionCookie(usuario, false);
            TempData["Success"] = "Cuenta creada correctamente. ¡Bienvenido a EcoRAEE UAC!";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Info"] = "Ha cerrado sesión correctamente.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

        private async Task IniciarSesionCookie(Usuario usuario, bool recordarme)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new(ClaimTypes.Name, usuario.NombreCompleto),
                new(ClaimTypes.Email, usuario.Correo),
                new(ClaimTypes.Role, usuario.Rol),
                new("RolEtiqueta", RolesSistema.ObtenerEtiqueta(usuario.Rol))
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = recordarme,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
                });
        }
    }
}
