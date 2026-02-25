using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Cursmanager.Models.ViewModels;

[Authorize]
public class ClasesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<UsuarioPersonalizado> _userManager;

    public ClasesController(ApplicationDbContext context, UserManager<UsuarioPersonalizado> userManager) { 
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
       
        // Incluimos Curso y Aula para ver los nombres en la tabla
        var clases = _context.Clases
            .Include(c => c.Curso)
            .Include(c => c.Aula)
            .Include(c => c.Etapa)
            .Include(c => c.Tutor)
            .Include(c => c.Sesiones)
            .Where(c => c.Curso.Activo == true);

        return View(await clases.ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        var maestros = await _userManager.GetUsersInRoleAsync("Catequista");
        ViewBag.CursoId = new SelectList(_context.Cursos, "Id", "Nombre");
        ViewBag.AulaId = new SelectList(_context.Aulas, "Id", "Nombre");
        // Buscamos usuarios que sean maestros para el desplegable
        ViewBag.MaestroId = new SelectList(maestros, "Id", "NombreCompleto");
        ViewBag.EtapaId = new SelectList(_context.Etapas, "Id", "Nombre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Clase clase)
    {
        if (ModelState.IsValid)
        {
            _context.Add(clase);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(clase);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var clase = await _context.Clases.FindAsync(id);
        if (clase != null)
        {
            // En lugar de _context.Cursos.Remove(curso);
            clase.IsDeleted = true;
            clase.FechaEliminacion = DateTime.Now;

            _context.Update(clase);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var clase = await _context.Clases.FindAsync(id);
        if (clase == null) return NotFound();

        var maestros = await _userManager.GetUsersInRoleAsync("Catequista");

        ViewBag.CursoId = new SelectList(_context.Cursos.Where(c => !c.IsDeleted), "Id", "Nombre", clase.CursoId);
        ViewBag.AulaId = new SelectList(_context.Aulas.Where(a => !a.IsDeleted), "Id", "Nombre", clase.AulaId);
        ViewBag.MaestroId = new SelectList(maestros, "Id", "NombreCompleto");
        ViewBag.EtapaId = new SelectList(_context.Etapas, "Id", "Nombre",clase.EtapaId);
        return View(clase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,CursoId,AulaId,TutorId,IsDeleted,EtapaId")] Clase clase)
    {
        if (id != clase.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Update(clase);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // Si falla, recargamos listas
        ViewBag.CursoId = new SelectList(_context.Cursos, "Id", "Nombre", clase.CursoId);
        ViewBag.AulaId = new SelectList(_context.Aulas, "Id", "Nombre", clase.AulaId);
        ViewBag.EtapaId = new SelectList(_context.Etapas, "Id", "Nombre",clase.EtapaId);
        return View(clase);
    }

    public async Task<IActionResult> Detail(int? id)
    {
        if (id == null) return NotFound();
        var clase = await _context.Clases
                .Include(c => c.Curso)
                .Include(c => c.Tutor) // Carga el catequista
                .Include(c => c.Etapa) // <--- Carga la etapa
                .Include(c => c.Asignaciones) // Carga la lista de alumnos
                    .ThenInclude(a => a.Alumno) // Carga los datos de cada alumno
                .FirstOrDefaultAsync(m => m.Id == id);

        if (clase == null)
        {
            // Si entra aquí, te devolverá el error 404 que ves
            return NotFound();
        }

        return View(clase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFromCurso([Bind("Nombre,CursoId,EtapaId,TutorId")] Clase clase)
    {
        if (ModelState.IsValid)
        {
            _context.Add(clase);
            await _context.SaveChangesAsync();

            // Volvemos a la vista del curso para ver la clase recién creada
            return RedirectToAction("Detail", "Cursos", new { id = clase.CursoId });
        }

        // Si algo falla, lo ideal es volver con un mensaje de error
        return RedirectToAction("Detail", "Cursos", new { id = clase.CursoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFromCurso(int id)
    {
        // Buscamos la clase y cargamos sus alumnos asignados
        var clase = await _context.Clases
            .Include(c => c.Asignaciones)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (clase == null)
        {
            return NotFound();
        }

        int cursoId = clase.CursoId; // Guardamos el ID del curso para saber a dónde volver

        // Si la clase tiene alumnos, vaciamos sus pupitres primero
        if (clase.Asignaciones.Any())
        {
            _context.AsignacionesAlumnos.RemoveRange(clase.Asignaciones);
        }

        // Ahora sí, borramos la clase
        _context.Clases.Remove(clase);
        await _context.SaveChangesAsync();

        // Redirigimos de vuelta al detalle del curso
        return RedirectToAction("Detail", "Cursos", new { id = cursoId });
    }

    // GET: Muestra la pantalla para elegir a quién pasamos de curso
    public async Task<IActionResult> Promocionar(int id)
    {
        var clase = await _context.Clases
            .Include(c => c.Asignaciones)
                .ThenInclude(a => a.Alumno)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (clase == null) return NotFound();

        var model = new PromocionClaseViewModel
        {
            ClaseOrigenId = clase.Id,
            NombreClaseOrigen = clase.Nombre,
            // Llenamos la lista de alumnos
            Alumnos = clase.Asignaciones.Select(a => new AlumnoPromocionItem
            {
                AlumnoId = a.AlumnoId,
                NombreCompleto = $"{a.Alumno.Nombre} {a.Alumno.Ape1} {a.Alumno.Ape2}"
            }).OrderBy(a => a.NombreCompleto).ToList()
        };

        // Cargamos los desplegables (solo cursos activos o futuros, y todas las etapas)
        ViewBag.CursosDisponibles = new SelectList(_context.Cursos.OrderByDescending(c => c.Id), "Id", "Nombre");
        ViewBag.EtapasDisponibles = new SelectList(_context.Etapas.OrderBy(e => e.Nombre), "Id", "Nombre");

        return View(model);
    }

    // POST: Recibe el formulario y crea las matrículas
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Promocionar(PromocionClaseViewModel model)
    {
        // Filtramos solo los que el usuario ha dejado con el check marcado
        var alumnosSeleccionados = model.Alumnos.Where(a => a.Seleccionado).ToList();

        foreach (var item in alumnosSeleccionados)
        {
            // TRUCO DE SEGURIDAD: Comprobamos que el alumno no esté ya matriculado en ese curso para evitar duplicados
            bool yaMatriculado = await _context.Matriculas
                .AnyAsync(m => m.AlumnoId == item.AlumnoId && m.CursoId == model.CursoDestinoId);

            if (!yaMatriculado)
            {
                var nuevaMatricula = new Matricula
                {
                    AlumnoId = item.AlumnoId,
                    CursoId = model.CursoDestinoId,
                    EtapaId = model.EtapaDestinoId,
                    FechaMatricula = DateTime.Now
                };
                _context.Matriculas.Add(nuevaMatricula);
            }
        }

        await _context.SaveChangesAsync();

        // Volvemos al curso destino para que el usuario vea a los niños listos para asignar a una nueva clase
        return RedirectToAction("Detail", "Cursos", new { id = model.CursoDestinoId });
    }
}