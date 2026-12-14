using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Controllers
{
    public class CampanasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CampanasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Campanas
        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            var query = _context.Campanas
                .Include(c => c.Participantes)
                .Include(c => c.Recolecciones)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var term = buscar.Trim().ToLower();
                query = query.Where(c =>
                    c.Nombre.ToLower().Contains(term) ||
                    c.Lugar.ToLower().Contains(term) ||
                    c.Responsable.ToLower().Contains(term));
            }

            var hoy = DateTime.Today;
            if (estado == "proximas")
            {
                query = query.Where(c => c.Fecha >= hoy);
            }
            else if (estado == "finalizadas")
            {
                query = query.Where(c => c.Fecha < hoy);
            }

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;

            var lista = await query.OrderByDescending(c => c.Fecha).ToListAsync();
            return View(lista);
        }

        // GET: Campanas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var campana = await _context.Campanas
                .Include(c => c.Participantes)
                .Include(c => c.Recolecciones)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (campana == null) return NotFound();

            return View(campana);
        }

        // GET: Campanas/Create
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public IActionResult Create()
        {
            return View(new Campana { Fecha = DateTime.Today.AddDays(7) });
        }

        // POST: Campanas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Fecha,Lugar,Responsable,Descripcion")] Campana campana)
        {
            if (ModelState.IsValid)
            {
                _context.Add(campana);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"La campaña \"{campana.Nombre}\" fue registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(campana);
        }

        // GET: Campanas/Edit/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var campana = await _context.Campanas.FindAsync(id);
            if (campana == null) return NotFound();

            return View(campana);
        }

        // POST: Campanas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Fecha,Lugar,Responsable,Descripcion")] Campana campana)
        {
            if (id != campana.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(campana);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Los datos de la campaña \"{campana.Nombre}\" se actualizaron con éxito.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CampanaExists(campana.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(campana);
        }

        // GET: Campanas/Delete/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var campana = await _context.Campanas
                .Include(c => c.Participantes)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (campana == null) return NotFound();

            return View(campana);
        }

        // POST: Campanas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var campana = await _context.Campanas
                .Include(c => c.Participantes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (campana != null)
            {
                // Desvincular participantes antes de eliminar la campaña
                foreach (var p in campana.Participantes)
                {
                    p.CampanaId = null;
                }
                _context.Campanas.Remove(campana);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"La campaña \"{campana.Nombre}\" fue eliminada del sistema.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CampanaExists(int id) => _context.Campanas.Any(e => e.Id == id);
    }
}
