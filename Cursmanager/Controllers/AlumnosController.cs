using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Cursmanager.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using System.Security.Cryptography.Xml;

[Authorize]
public class AlumnosController : Controller
{
    private readonly ApplicationDbContext _context;

    public AlumnosController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index(string searchString)
    {
        // A. Buscamos el curso activo (el que tiene el check)
        var cursoActivo = await _context.Cursos.FirstOrDefaultAsync(c => c.Activo);
        int cursoActivoId = cursoActivo?.Id ?? 0;
        ViewBag.NombreCursoActivo = cursoActivo?.Nombre ?? "Ninguno";

        // 1. Consulta base
        var alumnosQuery = _context.Alumnos.Where(a => !a.IsDeleted);

        // 2. Filtro de búsqueda
        if (!string.IsNullOrEmpty(searchString))
        {
            alumnosQuery = alumnosQuery.Where(s => s.Nombre.Contains(searchString)
                                           || s.Ape1.Contains(searchString)
                                           || s.Ape2.Contains(searchString));
        }

        ViewData["CurrentFilter"] = searchString;

        // 4. Proyectamos al ViewModel incluyendo la nueva lógica de matrícula
        var alumnos = await alumnosQuery
            .Select(a => new AlumnoDetalleViewModel
            {
                Id = a.Id,
                Nombre = $"{a.Nombre} {a.Ape1} {a.Ape2}",
                Email = a.Email,

                // --- NUEVO: ¿Está matriculado en el curso activo? ---
                EstaMatriculado = _context.Matriculas
                    .Any(m => m.AlumnoId == a.Id && m.CursoId == cursoActivoId),

                // --- NUEVO: ¿En qué etapa? ---
                EtapaNombre = _context.Matriculas
                    .Where(m => m.AlumnoId == a.Id && m.CursoId == cursoActivoId)
                    .Select(m => m.Etapa.Nombre)
                    .FirstOrDefault() ?? "",

                ClaseActual = _context.AsignacionesAlumnos
                    .Where(asig => asig.AlumnoId == a.Id && asig.Clase.CursoId == cursoActivoId)
                    .Select(asig => asig.Clase.Nombre)
                    .FirstOrDefault() ?? "Sin asignar",

                NumContactos = _context.Contactos.Count(c => c.AlumnoId == a.Id),
                ContactoPrincipal = _context.Contactos
                    .Where(c => c.AlumnoId == a.Id)
                    .Select(c => c.Relacion + ": " + c.Nombre)
                    .FirstOrDefault() ?? "Sin contactos"
            }).ToListAsync();

        return View(alumnos);
    }

    // 2. CREAR: Con los nuevos campos de apellidos
    public IActionResult Create() => View();


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Ape1,Ape2,Email,FechaNacimiento")] Alumno alumno)
    {
        if (ModelState.IsValid)
        {
            _context.Add(alumno);
            await _context.SaveChangesAsync();

            // Al crearlo, lo mandamos a editarlo por si quiere añadir contactos de inmediato
            return RedirectToAction(nameof(Edit), new { id = alumno.Id });
        }
        return View(alumno);
    }

    // 3. EDITAR: Cargando los datos correctos
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        // Cargamos el alumno con sus contactos para que la vista los muestre
        var alumno = await _context.Alumnos
            .Include(a => a.Contactos)
            .Include(a => a.Matriculas)
                .ThenInclude(m => m.Etapa)
            .Include(a => a.Matriculas)
                .ThenInclude(m => m.Etapa)
            .Include(a => a.Asignaciones)
                .ThenInclude(asig => asig.Clase)
                    .ThenInclude(c => c.Curso)
            .Include(a => a.Sacramentos)
            .Include(a => a.Asistencias)
                .ThenInclude(asist => asist.Sesion)
                    .ThenInclude(s => s.Clase)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

        if (alumno == null) return NotFound();

        // Montamos el Historial Académico año por año
        var historial = new List<MatriculaConEstadisticas>();
        // Ordenamos las matrículas (las más nuevas primero)
        foreach (var matricula in alumno.Matriculas.OrderByDescending(m => m.Curso?.Nombre))
        {
            // Buscamos si tiene una clase asignada en ESTE curso
            var asignacion = alumno.Asignaciones.FirstOrDefault(a => a.Clase?.CursoId == matricula.CursoId);

            // Filtramos las asistencias solo de ESTE curso (y de sesiones ya pasadas)
            var asistenciasDelCurso = alumno.Asistencias
                .Where(a => a.Sesion != null &&
                            a.Sesion.Clase.CursoId == matricula.CursoId &&
                            a.Sesion.Ejecutada)
                .ToList();

            var total = asistenciasDelCurso.Count;
            var faltas = asistenciasDelCurso.Count(a => !a.Asistio);

            historial.Add(new MatriculaConEstadisticas
            {
                Matricula = matricula,
                Asignacion = asignacion,
                TotalClases = total,
                Faltas = faltas,
                Asistencias = total - faltas
            });
        }

        var viewModel = new FichaAlumnoViewModel
        {
            Alumno = alumno,
            HistorialAcademico = historial
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Ape1,Ape2,Email,FechaNacimiento,IsDeleted,Direccion,Observaciones")] Alumno alumno)
    {
        if (id != alumno.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(alumno);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Alumnos.Any(e => e.Id == alumno.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // Si el modelo no es válido, volvemos a cargar los contactos para no romper la vista
        var alumnoConContactos = await _context.Alumnos
            .Include(a => a.Contactos)
            .FirstOrDefaultAsync(m => m.Id == id);

        return View(alumnoConContactos);
    }

    // 4. ASIGNAR CLASE: Mantenemos la lógica de búsqueda por ID int
    public async Task<IActionResult> AsignarClase(int id)
    {
        var alumno = await _context.Alumnos.FindAsync(id);
        if (alumno == null || alumno.IsDeleted) return NotFound();

        var asignacionActual = await _context.AsignacionesAlumnos
            .FirstOrDefaultAsync(a => a.AlumnoId == id);

        ViewBag.Clases = new SelectList(_context.Clases.Where(c => !c.IsDeleted), "Id", "Nombre", asignacionActual?.ClaseId);

        return View(alumno);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarClase(int alumnoId, int claseId)
    {
        var asignacionExistente = await _context.AsignacionesAlumnos
            .FirstOrDefaultAsync(a => a.AlumnoId == alumnoId);

        if (asignacionExistente != null)
        {
            asignacionExistente.ClaseId = claseId;
            asignacionExistente.FechaInscripcion = DateTime.Now;
            _context.Update(asignacionExistente);
        }
        else
        {
            _context.Add(new AsignacionAlumno
            {
                AlumnoId = alumnoId,
                ClaseId = claseId,
                FechaInscripcion = DateTime.Now
            });
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // 5. BORRADO LÓGICO
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var alumno = await _context.Alumnos.FindAsync(id);
        if (alumno != null)
        {
            alumno.IsDeleted = true;
            _context.Update(alumno);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var alumno = await _context.Alumnos
            .Include(a => a.Contactos) // <--- Importante para cargar los familiares
            .FirstOrDefaultAsync(m => m.Id == id);

        if (alumno == null) return NotFound();

        return View(alumno);
    }

    // ==========================================
    // 1. GET: Abre la pantallita para matricular
    // ==========================================
    public async Task<IActionResult> Matricular(int? id)
    {
        if (id == null) return NotFound();

        // Buscamos al alumno y sus matrículas previas
        var alumno = await _context.Alumnos
            .Include(a => a.Matriculas)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (alumno == null) return NotFound();

        var idsCursosActuales = alumno.Matriculas.Select(m => m.CursoId).ToList();

        // 3. Ahora la consulta SQL es facilísima para Entity Framework: 
        // "Tráeme los cursos cuyo ID no esté en esta lista de números"
        var cursosDisponibles = await _context.Cursos
            .Where(c => !idsCursosActuales.Contains(c.Id))
            .OrderByDescending(c => c.Nombre)
            .ToListAsync();

        ViewBag.CursoId = new SelectList(cursosDisponibles, "Id", "Nombre");
        ViewBag.AlumnoNombre = $"{alumno.Nombre} {alumno.Ape1}";
        ViewBag.EtapaId = new SelectList(_context.Etapas.OrderBy(e => e.Nombre), "Id", "Nombre");

        // Preparamos la ficha vacía
        var matricula = new Matricula
        {
            AlumnoId = alumno.Id,
            FechaMatricula = DateTime.Now
        };

        return View(matricula);
    }

    // ==========================================
    // 2. POST: Guarda la matrícula en la base de datos
    // ==========================================
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Matricular(Matricula matricula)
    {
        matricula.Id = 0;
        if (ModelState.IsValid)
        {
            // Por seguridad, comprobamos que no se haya matriculado dos veces sin querer
            bool yaExiste = await _context.Matriculas
                .AnyAsync(m => m.AlumnoId == matricula.AlumnoId && m.CursoId == matricula.CursoId);

            if (!yaExiste)
            {
                _context.Add(matricula);
                await _context.SaveChangesAsync();
            }

            // Si todo va bien, le devolvemos a su ficha
            return RedirectToAction("Edit", "Alumnos", new { id = matricula.AlumnoId });
        }

        // Si hay algún error, recargamos la vista (necesitamos volver a cargar el ViewBag)
        var alumno = await _context.Alumnos.FindAsync(matricula.AlumnoId);
        ViewBag.AlumnoNombre = $"{alumno?.Nombre} {alumno?.Ape1}";
        ViewBag.CursoId = new SelectList(_context.Cursos, "Id", "Nombre", matricula.CursoId);
        ViewBag.EtapaId = new SelectList(_context.Etapas.OrderBy(e => e.Nombre), "Id", "Nombre", matricula.EtapaId);

        return View(matricula);
    }
}