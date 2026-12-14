using EcoRAEE_UAC.Data;
using EcoRAEE_UAC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcoRAEE_UAC.Controllers
{
    [Authorize]
    public class ParticipantesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParticipantesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Participantes
        public async Task<IActionResult> Index(string? buscar, string? tipo, int? campanaId)
        {
            var query = _context.Participantes
                .Include(p => p.Campana)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var term = buscar.Trim().ToLower();
                query = query.Where(p =>
                    p.NombreCompleto.ToLower().Contains(term) ||
                    p.Correo.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(tipo))
            {
                query = query.Where(p => p.Tipo == tipo);
            }

            if (campanaId.HasValue)
            {
                query = query.Where(p => p.CampanaId == campanaId.Value);
            }

            ViewBag.Buscar = buscar;
            ViewBag.Tipo = tipo;
            ViewBag.CampanaId = campanaId;
            ViewBag.Campanas = new SelectList(await _context.Campanas.OrderByDescending(c => c.Fecha).ToListAsync(), "Id", "Nombre", campanaId);

            var lista = await query.OrderBy(p => p.NombreCompleto).ToListAsync();
            return View(lista);
        }

        // GET: Participantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var participante = await _context.Participantes
                .Include(p => p.Campana)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (participante == null) return NotFound();

            return View(participante);
        }

        // GET: Participantes/Create
        public async Task<IActionResult> Create(int? campanaId = null)
        {
            await CargarListas(campanaId);
            return View(new Participante { CampanaId = campanaId });
        }

        // POST: Participantes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombreCompleto,Tipo,Correo,CampanaId")] Participante participante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(participante);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Participante \"{participante.NombreCompleto}\" registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            await CargarListas(participante.CampanaId);
            return View(participante);
        }

        // GET: Participantes/Edit/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var participante = await _context.Participantes.FindAsync(id);
            if (participante == null) return NotFound();

            await CargarListas(participante.CampanaId);
            return View(participante);
        }

        // POST: Participantes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NombreCompleto,Tipo,Correo,CampanaId")] Participante participante)
        {
            if (id != participante.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(participante);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Datos de \"{participante.NombreCompleto}\" actualizados correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParticipanteExists(participante.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await CargarListas(participante.CampanaId);
            return View(participante);
        }

        // GET: Participantes/Delete/5
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var participante = await _context.Participantes
                .Include(p => p.Campana)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (participante == null) return NotFound();

            return View(participante);
        }

        // POST: Participantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = $"{RolesSistema.ComisionRSU},{RolesSistema.Docente}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var participante = await _context.Participantes.FindAsync(id);
            if (participante != null)
            {
                _context.Participantes.Remove(participante);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"El participante \"{participante.NombreCompleto}\" fue eliminado.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarListas(int? campanaId = null)
        {
            var campanas = await _context.Campanas.OrderByDescending(c => c.Fecha).ToListAsync();
            ViewBag.CampanaId = new SelectList(campanas, "Id", "Nombre", campanaId);
        }

        private bool ParticipanteExists(int id) => _context.Participantes.Any(e => e.Id == id);
    }
}
