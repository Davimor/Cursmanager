using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Cursmanager.Models.ViewModels;

namespace Cursmanager.Controllers
{
    [Authorize]
    public class SesionesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SesionesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sesiones/Index?claseId=5
        public async Task<IActionResult> Index(int claseId)
        {
            // Buscamos la clase con sus sesiones (ordenadas por fecha descendente, las más nuevas primero)
            var clase = await _context.Clases
                .Include(c => c.Sesiones.OrderBy(s => s.Fecha))
                .Where(c => c.Curso.Activo == true)
                .FirstOrDefaultAsync(c => c.Id == claseId);

            if (clase == null)
            {
                return NotFound();
            }

            // Le mandamos a la vista el objeto Clase entero, 
            // que ya lleva dentro su lista de Sesiones
            return View(clase);
        }


        // GET: Sesiones/Create?claseId=5
        public async Task<IActionResult> Create(int claseId)
        {
            var clase = await _context.Clases.FirstOrDefaultAsync(c => c.Id == claseId);
            if (clase == null) return NotFound();

            ViewBag.NombreClase = clase.Nombre;

            // Preparamos la sesión con valores por defecto
            var sesion = new Sesion
            {
                ClaseId = claseId,
                Fecha = DateTime.Today,
                Hora = new TimeSpan(17, 30, 0), // 17:30 por defecto
                DuracionMinutos = 60            // 1 hora por defecto
            };

            return View(sesion);
        }

        // POST: Sesiones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sesion sesion)
        {
            if (ModelState.IsValid)
            {
                // 1. Guardamos la sesión en la base de datos.
                // Al hacer SaveChanges, Entity Framework le asigna automáticamente un ID a 'sesion.Id'
                _context.Sesiones.Add(sesion);
                await _context.SaveChangesAsync();

                // 2. Buscamos a los alumnos activos que pertenecen a esa clase
                var alumnosEnClase = await _context.AsignacionesAlumnos
                    .Include(a => a.Alumno)
                    .Where(a => a.ClaseId == sesion.ClaseId && !a.Alumno.IsDeleted) // Solo alumnos no borrados
                    .Select(a => a.Alumno)
                    .ToListAsync();

                // 3. LA MAGIA: Creamos un registro de asistencia en positivo para cada alumno
                var listaAsistencias = new List<Asistencia>();

                foreach (var alumno in alumnosEnClase)
                {
                    listaAsistencias.Add(new Asistencia
                    {
                        SesionId = sesion.Id,
                        AlumnoId = alumno.Id,
                        Asistio = true // UX: Por defecto marcamos que SÍ han venido
                    });
                }

                // Guardamos todas las asistencias de golpe (mucho más rápido que una a una)
                _context.Asistencias.AddRange(listaAsistencias);
                await _context.SaveChangesAsync();

                // 4. Redirigimos directo a la pantalla de desmarcar a los que han faltado
                return RedirectToAction("Index", new { sesion.ClaseId });
            }

            // Si hay error de validación, recargamos la vista
            var claseInfo = await _context.Clases.FirstOrDefaultAsync(c => c.Id == sesion.ClaseId);
            ViewBag.NombreClase = claseInfo?.Nombre;
            return View(sesion);
        }

        // GET: Sesiones/PasarLista/5 (El 5 es el ID de la Sesión)
        public async Task<IActionResult> PasarLista(int id)
        {
            // 1. Buscamos la sesión y los datos de su clase
            var sesion = await _context.Sesiones
                .Include(s => s.Clase)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sesion == null) return NotFound();

            // 2. Buscamos a los alumnos que están matriculados en esa clase HOY
            var alumnosEnClase = await _context.AsignacionesAlumnos
                .Include(a => a.Alumno)
                .Where(a => a.ClaseId == sesion.ClaseId && !a.Alumno.IsDeleted) // Solo alumnos activos
                .Select(a => a.Alumno)
                .OrderBy(a => a.Nombre) // Los ordenamos alfabéticamente para que sea más fácil buscar
                .ToListAsync();

            // 3. Buscamos si ya hay asistencias guardadas para esta sesión
            // Esto es vital por si el catequista entra a editar una lista pasada
            var asistenciasExistentes = await _context.Asistencias
                .Where(a => a.SesionId == id)
                .ToDictionaryAsync(a => a.AlumnoId); // Diccionario para buscar súper rápido

            // 4. Preparamos el "paquete" (ViewModel) para la vista
            var viewModel = new PasarListaViewModel
            {
                SesionId = sesion.Id,
                ClaseId = sesion.ClaseId,
                NombreClase = sesion.Clase.Nombre,
                Fecha = sesion.Fecha,
                Tema = sesion.Tema,
                Alumnos = alumnosEnClase.Select(alumno =>
                {
                    // Comprobamos si este niño ya tenía una asistencia guardada hoy
                    bool yaExiste = asistenciasExistentes.TryGetValue(alumno.Id, out var asis);

                    return new AsistenciaItemViewModel
                    {
                        AsistenciaId = yaExiste ? asis.Id : 0, // 0 = Nunca se ha guardado en DB
                        AlumnoId = alumno.Id,
                        // Ajusta esto si en tu modelo tienes Nombre y Apellidos separados:
                        NombreCompleto = $"{alumno.Nombre}",
                        Asistio = yaExiste ? asis.Asistio : true // Por defecto: Sí ha venido (true)
                    };
                }).ToList()
            };

            return View(viewModel);
        }

        // POST: Sesiones/PasarLista
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PasarLista(PasarListaViewModel model)
        {
            if (model.Alumnos == null || !model.Alumnos.Any())
            {
                // Si no hay alumnos, simplemente devolvemos al calendario
                return RedirectToAction("Index", new { claseId = model.ClaseId });
            }

            // --- MAGIA NUEVA: Marcamos la sesión como completada ---
            var sesionDb = await _context.Sesiones.FindAsync(model.SesionId);
            if (sesionDb != null && !sesionDb.Ejecutada)
            {
                sesionDb.Ejecutada = true;
                _context.Update(sesionDb);
            }

            foreach (var item in model.Alumnos)
            {
                if (item.AsistenciaId == 0)
                {
                    // Caso A: Es la primera vez que pasamos lista a este niño en esta sesión
                    var nuevaAsistencia = new Asistencia
                    {
                        SesionId = model.SesionId,
                        AlumnoId = item.AlumnoId,
                        Asistio = item.Asistio
                    };
                    _context.Asistencias.Add(nuevaAsistencia);
                }
                else
                {
                    // Caso B: El catequista está editando una lista. Actualizamos el registro existente.
                    var asistenciaDb = await _context.Asistencias.FindAsync(item.AsistenciaId);
                    if (asistenciaDb != null)
                    {
                        asistenciaDb.Asistio = item.Asistio;
                        _context.Update(asistenciaDb);
                    }
                }
            }

            // Guardamos todos los cambios (inserts y updates) de golpe
            await _context.SaveChangesAsync();

            // Redirigimos de vuelta al calendario de la clase
            return RedirectToAction("Index", new { claseId = model.ClaseId });
        }

    }
}