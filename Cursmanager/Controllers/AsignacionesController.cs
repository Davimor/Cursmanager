using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Cursmanager.Controllers
{
    public class AsignacionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AsignacionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Asignaciones/Index (Listado general por si quieres ver todas las asignaciones)
        public async Task<IActionResult> Index()
        {
            var asignaciones = await _context.AsignacionesAlumnos
                .Include(a => a.Alumno)
                .Include(a => a.Clase)
                    .ThenInclude(c => c.Curso)
                .Include(a => a.Clase)
                    .ThenInclude(c => c.Etapa)
                .OrderByDescending(a => a.FechaInscripcion)
                .ToListAsync();

            return View(asignaciones);
        }

        // ==========================================
        // MÉTODO GET: Prepara el formulario
        // ==========================================
        public async Task<IActionResult> Create(int? alumnoId, int? cursoId)
        {
            if (alumnoId == null || cursoId == null) return NotFound();

            // 1. Buscamos la matrícula para saber en qué ETAPA se inscribió el niño
            var matricula = await _context.Matriculas
                .FirstOrDefaultAsync(m => m.AlumnoId == alumnoId && m.CursoId == cursoId);

            if (matricula == null)
            {
                // Si no hay matrícula, no podemos saber a qué etapa va.
                // Podríamos redirigir a matricular o mostrar un error.
                return RedirectToAction("Matricular", "Alumnos", new { id = alumnoId });
            }

            // 2. Preparamos las Clases: Filtradas por CURSO y por la ETAPA de la matrícula
            var clasesDisponibles = await _context.Clases
                .Where(c => c.CursoId == cursoId && c.EtapaId == matricula.EtapaId) // <--- FILTRO CLAVE
                .Select(c => new {
                    Id = c.Id,
                    NombreCompleto = $"{c.Nombre} ({c.Etapa.Nombre})"
                }).ToListAsync();

            ViewData["ClaseId"] = new SelectList(clasesDisponibles, "Id", "NombreCompleto");
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Nombre", alumnoId);

            // 3. CREAMOS EL MODELO (Igual que tú, para que la vista no explote)
            var asignacion = new AsignacionAlumno
            {
                AlumnoId = alumnoId.Value,
                FechaInscripcion = DateTime.Now
            };

            // Guardamos el CursoId para saber a dónde volver tras guardar
            ViewBag.CursoRetornoId = cursoId;

            // Opcional: Para mostrar un título bonito en la vista
            var alumno = await _context.Alumnos.FindAsync(alumnoId);
            ViewBag.NombreAlumno = $"{alumno?.Nombre} {alumno?.Ape1}";

            return View(asignacion);
        }

        // ==========================================
        // MÉTODO POST: Guarda en la base de datos
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AsignacionAlumno asignacion, int? cursoRetornoId)
        {
            // Si los datos son correctos, lo guardamos en la base de datos
            if (ModelState.IsValid)
            {
                _context.Add(asignacion);
                await _context.SaveChangesAsync();

                // LA MAGIA: Si veníamos del detalle de un curso, volvemos allí automáticamente
                if (cursoRetornoId.HasValue)
                {
                    return RedirectToAction("Detail", "Cursos", new { id = cursoRetornoId.Value });
                }

                // Si no, vamos al listado general de asignaciones
                return RedirectToAction(nameof(Index));
            }

            // --- Si falla algo (ej. no seleccionó clase), volvemos a cargar los combos ---
            ViewData["AlumnoId"] = new SelectList(_context.Alumnos, "Id", "Nombre", asignacion.AlumnoId);

            var clasesQuery = _context.Clases.Include(c => c.Etapa).AsQueryable();
            if (cursoRetornoId.HasValue) clasesQuery = clasesQuery.Where(c => c.CursoId == cursoRetornoId.Value);

            var clasesDisponibles = await clasesQuery.Select(c => new {
                Id = c.Id,
                NombreCompleto = $"{c.Nombre} ({c.Etapa.Nombre})"
            }).ToListAsync();

            ViewData["ClaseId"] = new SelectList(clasesDisponibles, "Id", "NombreCompleto", asignacion.ClaseId);
            ViewBag.CursoRetornoId = cursoRetornoId;

            return View(asignacion);
        }

        // ==========================================
        // MÉTODO DELETE: Para desapuntar a un niño
        // ==========================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, int? cursoRetornoId)
        {
            var asignacion = await _context.AsignacionesAlumnos.FindAsync(id);
            if (asignacion != null)
            {
                _context.AsignacionesAlumnos.Remove(asignacion);
                await _context.SaveChangesAsync();
            }

            // Si veníamos del detalle de una clase o curso, intentamos volver de forma inteligente
            if (cursoRetornoId.HasValue)
            {
                return RedirectToAction("Detail", "Cursos", new { id = cursoRetornoId.Value });
            }

            return Redirect(Request.Headers["Referer"].ToString()); // Vuelve a la página anterior
        }
    }
}