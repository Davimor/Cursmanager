using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;

namespace Cursmanager.Controllers
{
    // Dependiendo de tu lógica, quizás solo quieras que Admins y Párrocos editen esto:
    // [Authorize(Roles = "Admin, Parroco")] 
    [Authorize]
    public class SacramentosAlumnosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SacramentosAlumnosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SacramentosAlumnos/Create?alumnoId=5
        public async Task<IActionResult> Create(int alumnoId)
        {
            var alumno = await _context.Alumnos.FindAsync(alumnoId);
            if (alumno == null) return NotFound();

            // Pasamos el nombre del alumno a la vista para que el usuario sepa a quién está editando
            ViewBag.NombreAlumno = $"{alumno.Nombre} {alumno.Ape1} {alumno.Ape2}";

            // Preparamos el modelo con el ID del alumno ya incrustado
            var sacramento = new SacramentoAlumno
            {
                AlumnoId = alumnoId,
                Fecha = DateTime.Today // Por dar una fecha por defecto
            };

            return View(sacramento);
        }

        // POST: SacramentosAlumnos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SacramentoAlumno sacramento)
        {
            if (ModelState.IsValid)
            {
                _context.SacramentosAlumnos.Add(sacramento);
                await _context.SaveChangesAsync();

                // ¡Magia! Guardamos y lo devolvemos a la ficha del alumno
                return RedirectToAction("Edit", "Alumnos", new { id = sacramento.AlumnoId });
            }

            // Si falla la validación, recargamos el nombre para la vista
            var alumno = await _context.Alumnos.FindAsync(sacramento.AlumnoId);
            ViewBag.NombreAlumno = alumno != null ? $"{alumno.Nombre} {alumno.Ape1} {alumno.Ape2}" : "Alumno desconocido";

            return View(sacramento);
        }

        // GET: SacramentosAlumnos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sacramento = await _context.SacramentosAlumnos
                .Include(s => s.Alumno) // Incluimos el alumno para sacar su nombre
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sacramento == null) return NotFound();

            ViewBag.NombreAlumno = $"{sacramento.Alumno.Nombre} {sacramento.Alumno.Ape1} {sacramento.Alumno.Ape2}";
            return View(sacramento);
        }

        // POST: SacramentosAlumnos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SacramentoAlumno sacramento)
        {
            if (id != sacramento.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sacramento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SacramentoExists(sacramento.Id)) return NotFound();
                    else throw;
                }
                // De vuelta a la ficha del alumno
                return RedirectToAction("Edit", "Alumnos", new { id = sacramento.AlumnoId });
            }

            var alumno = await _context.Alumnos.FindAsync(sacramento.AlumnoId);
            ViewBag.NombreAlumno = alumno != null ? $"{alumno.Nombre} {alumno.Ape1} {alumno.Ape2}" : "Alumno desconocido";

            return View(sacramento);
        }

        // POST: SacramentosAlumnos/Delete/5
        // Lo hacemos por POST directamente para poner un botón de borrado rápido en la lista
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sacramento = await _context.SacramentosAlumnos.FindAsync(id);
            if (sacramento != null)
            {
                var alumnoId = sacramento.AlumnoId; // Guardamos el ID antes de borrar
                _context.SacramentosAlumnos.Remove(sacramento);
                await _context.SaveChangesAsync();

                return RedirectToAction("Edit", "Alumnos", new { id = alumnoId });
            }

            return RedirectToAction("Index", "Alumnos"); // Fallback por si hay error
        }

        private bool SacramentoExists(int id)
        {
            return _context.SacramentosAlumnos.Any(e => e.Id == id);
        }
    }
}