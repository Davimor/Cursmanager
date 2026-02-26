using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;

[Authorize]
public class CursosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<UsuarioPersonalizado> _userManager;
    public CursosController(ApplicationDbContext context, UserManager<UsuarioPersonalizado> userManager){
        _context = context;
        _userManager = userManager;
    } 

    public async Task<IActionResult> Index() => View(await _context.Cursos.OrderByDescending(c=>c.Nombre).ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Curso curso)
    {
        if (ModelState.IsValid)
        {
            _context.Add(curso);
            await _context.SaveChangesAsync();

            if (curso.Activo)
            {
                // Apagamos todos los demás
                await DesactivarOtrosCursosAsync(curso.Id);
                await _context.SaveChangesAsync(); // Guardamos el "apagado" de los otros
            }

            return RedirectToAction(nameof(Index));
        }
        return View(curso);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso != null)
        {
            // En lugar de _context.Cursos.Remove(curso);
            curso.IsDeleted = true;
            curso.FechaEliminacion = DateTime.Now;
            curso.Activo = false; // Si es un curso, lo desactivamos también

            _context.Update(curso);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Cursos/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        // Buscamos el curso asegurándonos de que no esté borrado lógicamente
        var curso = await _context.Cursos
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

        if (curso == null) return NotFound();

        return View(curso);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Activo,IsDeleted,FechaEliminacion")] Curso curso)
    {
        if (id != curso.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(curso);

                if (curso.Activo)
                {
                    // Apagamos el resto
                    await DesactivarOtrosCursosAsync(curso.Id);
                }

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CursoExists(curso.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(curso);
    }
    private bool CursoExists(int id)
    {
        // Verificamos si existe algún curso con ese ID que no esté borrado lógicamente
        return _context.Cursos.Any(e => e.Id == id && !e.IsDeleted);
    }

    // Asegúrate de estar en CursosController.cs
    public async Task<IActionResult> Detail(int? id) // Puede que lo llames Details (en plural)
    {
        if (id == null) return NotFound();

        // 1. CARGAMOS EL CURSO (y todo su árbol: Clases > Etapa, Tutor, Alumnos)
        var curso = await _context.Cursos
            .Include(c => c.Clases)
                .ThenInclude(cl => cl.Etapa) // Cargamos la etapa de las clases
            .Include(c => c.Clases)
                .ThenInclude(cl => cl.Tutor)
            .Include(c => c.Clases)
                .ThenInclude(cl => cl.Asignaciones)
                    .ThenInclude(a => a.Alumno)
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (curso == null) return NotFound();

        // 2. ¿Quiénes YA TIENEN CLASE en este curso?
        // Sacamos una lista solo con los IDs de los niños que ya están ubicados
        var idsAsignados = await _context.AsignacionesAlumnos
            .Where(a => a.Clase.CursoId == id)
            .Select(a => a.AlumnoId)
            .ToListAsync();

        // 3. LA NUEVA MAGIA: Buscamos las MATRÍCULAS pendientes
        // Buscamos a los matriculados en este curso, cuyo ID no esté en la lista de arriba
        var matriculasPendientes = await _context.Matriculas
            .Include(m => m.Alumno) // Traemos los datos del niño
            .Include(m => m.Etapa)  // Traemos los datos de la etapa que eligió
            .Where(m => m.CursoId == id && !idsAsignados.Contains(m.AlumnoId))
            .OrderBy(m => m.Etapa.Nombre) // Los ordenamos por Etapa para que salgan agrupados
            .ThenBy(m => m.Alumno.Nombre)
            .ToListAsync();

        var maestros = await _userManager.GetUsersInRoleAsync("Catequista");
        // 4. Lo pasamos a la vista con el nuevo nombre
        ViewBag.MatriculasPendientes = matriculasPendientes;
        // Añadimos estas dos líneas para alimentar el Modal
        ViewBag.EtapasDisponibles = new SelectList(_context.Etapas.OrderBy(e => e.Nombre), "Id", "Nombre");
        ViewBag.TutoresDisponibles = new SelectList(maestros, "Id", "NombreCompleto");

        return View(curso);
    }

    [HttpPost]
    public IActionResult SetCurso(int? id)
    {
        if (id.HasValue)
        {
            // Guardamos el ID en una cookie que dura 1 año
            Response.Cookies.Append("CursoSeleccionadoId", id.Value.ToString(),
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1) });
        }
        else
        {
            // Si elige "Ver todo", borramos la cookie
            Response.Cookies.Delete("CursoSeleccionadoId");
        }

        // Volvemos a la página donde estábamos
        return Redirect(Request.Headers["Referer"].ToString());
    }

    // GET: Cursos/MatricularMasivo/5
    public async Task<IActionResult> MatricularMasivo(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null) return NotFound();

        // Buscamos a los alumnos que TODAVÍA NO están matriculados en este curso
        var alumnosNoMatriculados = await _context.Alumnos
            .Where(a => !a.Matriculas.Any(m => m.CursoId == id))
            .OrderBy(a => a.Nombre)
            .ToListAsync();

        ViewBag.CursoNombre = curso.Nombre;
        ViewBag.CursoId = curso.Id;
        ViewBag.EtapaId = new SelectList(await _context.Etapas.OrderBy(e => e.Nombre).ToListAsync(), "Id", "Nombre");

        return View(alumnosNoMatriculados);
    }

    // POST: Cursos/GuardarMatriculasMasivas
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarMatriculasMasivas(int cursoId, List<int> alumnosSeleccionados, int etapaId)
    {
        if (alumnosSeleccionados != null && alumnosSeleccionados.Any())
        {
            var nuevasMatriculas = alumnosSeleccionados.Select(alumnoId => new Matricula
            {
                CursoId = cursoId,
                AlumnoId = alumnoId,
                EtapaId = etapaId,
                FechaMatricula = DateTime.Now
            }).ToList();

            await _context.Matriculas.AddRangeAsync(nuevasMatriculas);
            await _context.SaveChangesAsync();
        }

        // Volvemos a la pantalla de detalles del curso
        return RedirectToAction(nameof(Detail), new { id = cursoId });
    }

    private async Task DesactivarOtrosCursosAsync(int cursoActualId)
    {
        // Buscamos todos los cursos que estén activos EXCEPTO el que estamos guardando
        var cursosActivosAntiguos = await _context.Cursos
            .Where(c => c.Activo == true && c.Id != cursoActualId)
            .ToListAsync();

        if (cursosActivosAntiguos.Any())
        {
            foreach (var curso in cursosActivosAntiguos)
            {
                curso.Activo = false;
                _context.Update(curso);
            }
        }
    }

}