using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Microsoft.AspNetCore.Authorization;

namespace Cursmanager.Controllers
{
    [Authorize]
    public class ContactosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contactos/Create?alumnoId=5
        public IActionResult Create(int alumnoId)
        {
            // Buscamos el nombre del alumno para mostrarlo en el título de la vista
            var alumno = _context.Alumnos.Find(alumnoId);
            if (alumno == null) return NotFound();

            ViewBag.AlumnoNombre = $"{alumno.Nombre} {alumno.Ape1}";
            ViewBag.AlumnoId = alumnoId;

            return View();
        }

        // POST: Contactos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlumnoId,Relacion,Nombre,Telefono,Email,Direccion")] Contacto contacto)
        {
            // Limpiamos la validación de la propiedad 'Alumno' para que no de guerra
            ModelState.Remove("Alumno");

            if (ModelState.IsValid)
            {
                _context.Add(contacto);
                await _context.SaveChangesAsync();
                return RedirectToAction("Edit", "Alumnos", new { id = contacto.AlumnoId });
            }

            // SI LLEGAMOS AQUÍ, es que ha fallado. 
            // Vamos a reenviar el nombre del alumno para que la vista no se rompa
            var alumno = await _context.Alumnos.FindAsync(contacto.AlumnoId);
            ViewBag.AlumnoNombre = $"{alumno?.Nombre} {alumno?.Ape1}";
            ViewBag.AlumnoId = contacto.AlumnoId;

            return View(contacto);
        }

        // GET: Contactos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contacto = await _context.Contactos
                .Include(c => c.Alumno)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contacto == null) return NotFound();

            return View(contacto);
        }

        // POST: Contactos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AlumnoId,Relacion,Nombre,Telefono,Email,Direccion")] Contacto contacto)
        {
            if (id != contacto.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(contacto);
                await _context.SaveChangesAsync();
                return RedirectToAction("Edit", "Alumnos", new { id = contacto.AlumnoId });
            }
            return View(contacto);
        }

        // POST: Contactos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var contacto = await _context.Contactos.FindAsync(id);
            if (contacto == null) return NotFound();

            int alumnoId = contacto.AlumnoId;
            _context.Contactos.Remove(contacto);
            await _context.SaveChangesAsync();

            return RedirectToAction("Edit", "Alumnos", new { id = alumnoId });
        }
    }
}