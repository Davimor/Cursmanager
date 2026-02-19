using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Microsoft.AspNetCore.Authorization;

[Authorize]
public class CursosController : Controller
{
    private readonly ApplicationDbContext _context;
    public CursosController(ApplicationDbContext context) => _context = context;

    public async Task<IActionResult> Index() => View(await _context.Cursos.ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Curso curso)
    {
        if (ModelState.IsValid)
        {
            _context.Add(curso);
            await _context.SaveChangesAsync();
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

    public async Task<IActionResult> Detail(int? id) // Normalmente es Details (en plural), asegúrate de que coincida con tu enlace
    {
        if (id == null)
        {
            return NotFound();
        }

        // 1. Tu código actual: Trae el curso y todo su árbol de datos
        var curso = await _context.Cursos
            .Include(c => c.Clases)
                .ThenInclude(cl => cl.Tutor)
            .Include(c => c.Clases)
                .ThenInclude(cl => cl.Asignaciones)
                    .ThenInclude(a => a.Alumno)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (curso == null)
        {
            return NotFound();
        }

        // --- AQUÍ EMPIEZA LO NUEVO ---

        // 2. Buscamos alumnos que NO tengan ninguna asignación en clases de ESTE curso
        // La lógica es: "Tráeme alumnos donde NINGUNA ( !Any ) de sus asignaciones apunte a este curso"
        var alumnosSinClase = await _context.Alumnos
            .Where(a => !a.Asignaciones.Any(asig => asig.Clase.CursoId == id))
            .ToListAsync();

        // 3. Metemos esa lista en la "mochila" (ViewBag) para que la vista la vea
        ViewBag.AlumnosSinClase = alumnosSinClase;

        // --- AQUÍ TERMINA LO NUEVO ---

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
}