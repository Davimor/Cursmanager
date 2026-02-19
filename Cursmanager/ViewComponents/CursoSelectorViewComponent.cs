using Azure.Core;
using Cursmanager.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cursmanager.ViewComponents
{
    public class CursoSelectorViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        public CursoSelectorViewComponent(ApplicationDbContext context) => _context = context;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cursos = await _context.Cursos.OrderByDescending(c => c.Nombre).ToListAsync();

            // Leemos el ID del curso de la Cookie (si no hay, usamos el último activo)
            var seleccionadoId = Request.Cookies["CursoSeleccionadoId"];
            ViewBag.CursoIdActual = seleccionadoId;

            return View(cursos);
        }
    }
}
