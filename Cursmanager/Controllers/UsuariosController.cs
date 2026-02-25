using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

[Authorize(Roles = "Admin, Parroco")] // Solo usuarios logueados
public class UsuariosController : Controller
{
    private readonly UserManager<UsuarioPersonalizado> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsuariosController(UserManager<UsuarioPersonalizado> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // LISTADO DE USUARIOS
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        
        var usuarios = await _userManager.Users
            .Select(u => new UsuarioViewModel
            {
                Id = u.Id,
                Email = u.Email,
                NombreCompleto = u.NombreCompleto,
                Rol = u.Rol
            }).ToListAsync();

        return View(usuarios);
    }

    // GET: Usuarios/Create
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var rolesDb = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
        ViewBag.Roles = new SelectList(rolesDb);
        return View();
    }

    // POST: Usuarios/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(UsuarioPersonalizado model, string password)
    {
        if (ModelState.IsValid)
        {
            var user = new UsuarioPersonalizado
            {
                UserName = model.Email,
                Email = model.Email,
                NombreCompleto = model.NombreCompleto,
                Rol = model.Rol, // Tu columna
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                // Asignamos el rol en la tabla de Identity
                await _userManager.AddToRoleAsync(user, model.Rol);
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors) ModelState.AddModelError("", error.Description);
        }
        var rolesDb = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
        ViewBag.Roles = new SelectList(rolesDb);
        return View(model);
    }

    // GET: Usuarios/Edit/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var rolesDb = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
        ViewBag.Roles = new SelectList(rolesDb);
        return View(user);
    }

    // POST: Usuarios/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(string id, UsuarioPersonalizado model)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        user.Email = model.Email;
        user.UserName = model.Email;
        user.NombreCompleto = model.NombreCompleto;

        // Gestión del cambio de Rol
        if (user.Rol != model.Rol)
        {
            // 1. Quitamos roles antiguos en Identity
            var rolesActuales = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, rolesActuales);

            // 2. Añadimos el nuevo rol en Identity
            await _userManager.AddToRoleAsync(user, model.Rol);

            // 3. Actualizamos tu columna personalizada
            user.Rol = model.Rol;
        }

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded) return RedirectToAction(nameof(Index));

        var rolesDb = await _roleManager.Roles.Select(r => r.Name).ToListAsync();
        ViewBag.Roles = new SelectList(rolesDb);
        return View(model);
    }

    public async Task<IActionResult> CambiarPassword(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var model = new CambiarPasswordViewModel { Id = id, Email = user.Email };
        return View(model);
    }

    // POST: Usuarios/CambiarPassword
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarPassword(CambiarPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByIdAsync(model.Id);
        if (user == null) return NotFound();

        // 1. Eliminamos la password actual (sin pedir la vieja)
        await _userManager.RemovePasswordAsync(user);

        // 2. Añadimos la nueva
        var result = await _userManager.AddPasswordAsync(user, model.NuevaPassword);

        if (result.Succeeded)
        {
            TempData["Mensaje"] = $"Contraseña actualizada para {user.Email}";
            return RedirectToAction("Index"); // Vuelve al listado de usuarios
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }
        return View(model);
    }


}