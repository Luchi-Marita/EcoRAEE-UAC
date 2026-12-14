using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Controllers
{
    public class MaterialEducativoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] ExtensionesPermitidas =
            { ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".gif", ".mp4", ".webm" };

        public MaterialEducativoController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: MaterialEducativo
        public async Task<IActionResult> Index(string? buscar, string? tipo)
        {
            var query = _context.MaterialesEducativos.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var term = buscar.Trim().ToLower();
                query = query.Where(m => m.Titulo.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(tipo))
            {
                query = query.Where(m => m.Tipo == tipo);
            }

            ViewBag.Buscar = buscar;
            ViewBag.Tipo = tipo;

            var lista = await query.OrderByDescending(m => m.FechaPublicacion).ToListAsync();
            return View(lista);
        }

        // GET: MaterialEducativo/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var material = await _context.MaterialesEducativos
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (material == null) return NotFound();

            return View(material);
        }

        // GET: MaterialEducativo/Create
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public IActionResult Create()
        {
            return View(new MaterialEducativo { FechaPublicacion = DateTime.Today });
        }

        // POST: MaterialEducativo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        [RequestSizeLimit(52_428_800)] // 50 MB máximo
        public async Task<IActionResult> Create(
            [Bind("Id,Titulo,Tipo,UrlArchivo,FechaPublicacion")] MaterialEducativo material,
            IFormFile? archivoSubido)
        {
            bool esAjax = Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (archivoSubido != null && archivoSubido.Length > 0)
            {
                var ext = Path.GetExtension(archivoSubido.FileName).ToLowerInvariant();
                if (!ExtensionesPermitidas.Contains(ext))
                {
                    ModelState.AddModelError("UrlArchivo", "Formato de archivo no permitido. Use PDF, PNG, JPG, WEBP, GIF o MP4.");
                }
                else
                {
                    var carpeta = Path.Combine(_env.WebRootPath, "uploads", "materiales");
                    Directory.CreateDirectory(carpeta);

                    var nombreSeguro = $"{Guid.NewGuid():N}{ext}";
                    var rutaCompleta = Path.Combine(carpeta, nombreSeguro);

                    using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await archivoSubido.CopyToAsync(stream);
                    }

                    material.UrlArchivo = $"/uploads/materiales/{nombreSeguro}";
                }
            }
            else if (string.IsNullOrWhiteSpace(material.UrlArchivo))
            {
                ModelState.AddModelError("UrlArchivo", "Debe subir un archivo o ingresar un enlace URL válido.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(material);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"El material \"{material.Titulo}\" fue publicado en la galería.";

                if (esAjax)
                {
                    return Json(new { ok = true, redirectUrl = Url.Action(nameof(Index)) });
                }
                return RedirectToAction(nameof(Index));
            }

            if (esAjax)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { ok = false, errores });
            }

            return View(material);
        }

        // GET: MaterialEducativo/Edit/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var material = await _context.MaterialesEducativos.FindAsync(id);
            if (material == null) return NotFound();

            return View(material);
        }

        // POST: MaterialEducativo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Titulo,Tipo,UrlArchivo,FechaPublicacion")] MaterialEducativo material,
            IFormFile? archivoSubido)
        {
            if (id != material.Id) return NotFound();

            if (archivoSubido != null && archivoSubido.Length > 0)
            {
                var ext = Path.GetExtension(archivoSubido.FileName).ToLowerInvariant();
                if (!ExtensionesPermitidas.Contains(ext))
                {
                    ModelState.AddModelError("UrlArchivo", "Formato de archivo no permitido.");
                }
                else
                {
                    var carpeta = Path.Combine(_env.WebRootPath, "uploads", "materiales");
                    Directory.CreateDirectory(carpeta);
                    var nombreSeguro = $"{Guid.NewGuid():N}{ext}";
                    var rutaCompleta = Path.Combine(carpeta, nombreSeguro);
                    using var stream = new FileStream(rutaCompleta, FileMode.Create);
                    await archivoSubido.CopyToAsync(stream);
                    material.UrlArchivo = $"/uploads/materiales/{nombreSeguro}";
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(material);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Material \"{material.Titulo}\" actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MaterialExists(material.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(material);
        }

        // GET: MaterialEducativo/Delete/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var material = await _context.MaterialesEducativos
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (material == null) return NotFound();

            return View(material);
        }

        // POST: MaterialEducativo/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var material = await _context.MaterialesEducativos.FindAsync(id);
            if (material != null)
            {
                _context.MaterialesEducativos.Remove(material);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"El material \"{material.Titulo}\" fue eliminado de la galería.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MaterialExists(int id) => _context.MaterialesEducativos.Any(e => e.Id == id);
    }
}
