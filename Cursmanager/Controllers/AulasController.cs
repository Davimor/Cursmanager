using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class AulasController : Controller
{
    private readonly ApplicationDbContext _context;
    public AulasController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Aulas.ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Aula aula)
    {
        if (ModelState.IsValid)
        {
            _context.Add(aula);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(aula);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var aula = await _context.Aulas.FindAsync(id);
        if (aula != null)
        {
            // En lugar de _context.Cursos.Remove(curso);
            aula.IsDeleted = true;
            aula.FechaEliminacion = DateTime.Now;

            _context.Update(aula);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var aula = await _context.Aulas.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        if (aula == null) return NotFound();
        return View(aula);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Capacidad,IsDeleted,FechaEliminacion")] Aula aula)
    {
        if (id != aula.Id) return NotFound();
        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(aula);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Aulas.Any(e => e.Id == aula.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(aula);
    }
}