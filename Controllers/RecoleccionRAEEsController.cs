using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Controllers
{
    [Authorize]
    public class RecoleccionRAEEsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public static readonly string[] TiposResiduoEstandar =
        {
            "Equipos de cómputo y periféricos",
            "Monitores y pantallas",
            "Celulares y tablets",
            "Electrodomésticos pequeños",
            "Pilas y baterías",
            "Cables y accesorios",
            "Otros RAEE"
        };

        public static readonly string[] LugaresUacEstandar =
        {
            "Campus Larapa - Explanada",
            "Campus Larapa - Pabellón Ingeniería",
            "Facultad de Ciencias de la Salud",
            "Biblioteca Central UAC",
            "Sede Qollana",
            "Plaza de Armas de San Jerónimo",
            "Otro punto de acopio"
        };

        public RecoleccionRAEEsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: RecoleccionRAEEs
        public async Task<IActionResult> Index(string? tipoResiduo, int? campanaId, DateTime? fechaInicio, DateTime? fechaFin)
        {
            var query = _context.RecoleccionesRAEE
                .Include(r => r.Campana)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tipoResiduo))
                query = query.Where(r => r.TipoResiduo == tipoResiduo);

            if (campanaId.HasValue)
                query = query.Where(r => r.CampanaId == campanaId.Value);

            if (fechaInicio.HasValue)
                query = query.Where(r => r.Fecha >= fechaInicio.Value.Date);

            if (fechaFin.HasValue)
                query = query.Where(r => r.Fecha <= fechaFin.Value.Date);

            var lista = await query.OrderByDescending(r => r.Fecha).ToListAsync();

            ViewBag.TipoResiduo = tipoResiduo;
            ViewBag.CampanaId = campanaId;
            ViewBag.FechaInicio = fechaInicio?.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin?.ToString("yyyy-MM-dd");
            ViewBag.TiposResiduo = TiposResiduoEstandar;
            ViewBag.Campanas = new SelectList(await _context.Campanas.OrderByDescending(c => c.Fecha).ToListAsync(), "Id", "Nombre", campanaId);

            // Resumen visual
            var totalKg = Math.Round(lista.Sum(r => r.Cantidad), 2);
            ViewBag.TotalKg = totalKg;
            ViewBag.TotalRegistros = lista.Count;
            ViewBag.ResumenTipos = lista
                .GroupBy(r => r.TipoResiduo)
                .Select(g => new { Tipo = g.Key, Kg = Math.Round(g.Sum(x => x.Cantidad), 2) })
                .OrderByDescending(x => x.Kg)
                .ToList();

            return View(lista);
        }

        // GET: RecoleccionRAEEs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var recoleccion = await _context.RecoleccionesRAEE
                .Include(r => r.Campana)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (recoleccion == null) return NotFound();

            return View(recoleccion);
        }

        // GET: RecoleccionRAEEs/Create
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente},{RolesSistema.Estudiante}")]
        public async Task<IActionResult> Create()
        {
            await CargarListas();
            return View(new RecoleccionRAEE { Fecha = DateTime.Today });
        }

        // POST: RecoleccionRAEEs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente},{RolesSistema.Estudiante}")]
        public async Task<IActionResult> Create([Bind("Id,TipoResiduo,Cantidad,LugarRecoleccion,Fecha,CampanaId")] RecoleccionRAEE recoleccion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(recoleccion);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Se registró la recolección de {recoleccion.Cantidad:N2} kg de {recoleccion.TipoResiduo}.";
                return RedirectToAction(nameof(Index));
            }
            await CargarListas(recoleccion.CampanaId);
            return View(recoleccion);
        }

        // GET: RecoleccionRAEEs/Edit/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente},{RolesSistema.Estudiante}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var recoleccion = await _context.RecoleccionesRAEE.FindAsync(id);
            if (recoleccion == null) return NotFound();

            await CargarListas(recoleccion.CampanaId);
            return View(recoleccion);
        }

        // POST: RecoleccionRAEEs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente},{RolesSistema.Estudiante}")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TipoResiduo,Cantidad,LugarRecoleccion,Fecha,CampanaId")] RecoleccionRAEE recoleccion)
        {
            if (id != recoleccion.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recoleccion);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Registro de recolección RAEE actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecoleccionExists(recoleccion.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await CargarListas(recoleccion.CampanaId);
            return View(recoleccion);
        }

        // GET: RecoleccionRAEEs/Delete/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var recoleccion = await _context.RecoleccionesRAEE
                .Include(r => r.Campana)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (recoleccion == null) return NotFound();

            return View(recoleccion);
        }

        // POST: RecoleccionRAEEs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recoleccion = await _context.RecoleccionesRAEE.FindAsync(id);
            if (recoleccion != null)
            {
                _context.RecoleccionesRAEE.Remove(recoleccion);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Registro de recolección eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarListas(int? campanaId = null)
        {
            ViewBag.TiposResiduo = new SelectList(TiposResiduoEstandar);
            ViewBag.LugaresUac = new SelectList(LugaresUacEstandar);
            ViewBag.CampanaId = new SelectList(await _context.Campanas.OrderByDescending(c => c.Fecha).ToListAsync(), "Id", "Nombre", campanaId);
        }

        private bool RecoleccionExists(int id) => _context.RecoleccionesRAEE.Any(e => e.Id == id);
    }
}
