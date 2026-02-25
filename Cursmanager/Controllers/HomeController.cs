using Cursmanager.Data;
using Cursmanager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Cursmanager.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Authorize]
        public async Task<IActionResult> Index()
        {
            //var model = new DashboardViewModel
            //{
            //    TotalAlumnos = await _context.Alumnos.CountAsync(a => !a.IsDeleted),
            //    TotalClases = await _context.Clases.CountAsync(),
            //    TotalAsignaciones = await _context.AsignacionesAlumnos.CountAsync(),

            //    UltimosAlumnos = await _context.Alumnos
            //        .Where(a => !a.IsDeleted)
            //        .OrderByDescending(a => a.Id)
            //        .Take(5)
            //    .ToListAsync(),

            //    ClasesPopulares = await _context.Clases
            //        .Include(c => c.Asignaciones)
            //        .OrderByDescending(c => c.Asignaciones.Count)
            //        .Take(5)
            //        .ToListAsync()
            //};

            //return View(model);

            // 1. Buscamos el curso activo
            var cursoActivo = await _context.Cursos.FirstOrDefaultAsync(c => c.Activo);

            if (cursoActivo == null)
            {
                return RedirectToAction("Index","Cursos"); // O una vista de aviso
            }

            int cursoId = cursoActivo?.Id ?? 0;
            // 2. Estadísticas para los indicadores (Kpis)
            var model = new DashboardViewModel
            {
                // Estadísticas Globales (lo que tenías antes)
                TotalAlumnosGlobal = await _context.Alumnos.CountAsync(a => !a.IsDeleted),
                NombreCursoActivo = cursoActivo?.Nombre ?? "No hay curso activo",

                // Estadísticas del Curso (lo nuevo)
                TotalMatriculadosCurso = await _context.Matriculas.CountAsync(m => m.CursoId == cursoId),

                TotalClasesCurso = await _context.Clases.CountAsync(c => c.CursoId == cursoId),

                UltimosAlumnos = await _context.Alumnos
        .Where(a => !a.IsDeleted)
        .OrderByDescending(a => a.Id)
        .Take(5)
        .ToListAsync(),

                // Clases del curso actual ordenadas por alumnos
                ClasesDelCurso = await _context.Clases
        .Where(c => c.CursoId == cursoId)
        .Include(c => c.Asignaciones)
        .OrderByDescending(c => c.Asignaciones.Count)
        .Take(5)
        .ToListAsync()
            };

            return View(model);

        }

        [AllowAnonymous]
        public IActionResult NotFoundPage()
        {
            return View("NotFound");
        }


        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Captura el ID de la petición para que el usuario pueda reportarlo
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
