using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Data;
using Cursmanager.Models;
using Cursmanager.Models.ViewModels;

namespace Cursmanager.Controllers
{
    [Authorize(Roles = "Admin, Parroco")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<UsuarioPersonalizado> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<UsuarioPersonalizado> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new AdminPanelViewModel();

            // 1. Cargamos las aulas
            viewModel.Aulas = await _context.Aulas.ToListAsync();

            // 2. Cargamos los usuarios y sus roles
            var usuariosDb = await _userManager.Users.ToListAsync();
            var usuariosConRol = new List<UsuarioViewModel>();

            foreach (var user in usuariosDb)
            {
                var roles = await _userManager.GetRolesAsync(user);
                usuariosConRol.Add(new UsuarioViewModel
                {
                    Id = user.Id,
                    NombreCompleto = user.NombreCompleto, // Asegúrate de que tu clase UsuarioPersonalizado tenga esta propiedad
                    Email = user.Email,
                    Rol = roles.FirstOrDefault() ?? "Sin Rol"
                });
            }

            viewModel.Usuarios = usuariosConRol;

            return View(viewModel);
        }
    }
}