using Microsoft.AspNetCore.Identity;
using Cursmanager.Models;

namespace Cursmanager.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
    {
        // Gestores de roles y usuarios
        var userManager = service.GetRequiredService<UserManager<UsuarioPersonalizado>>();
        var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();

        // 1. Crear Roles si no existen
        string[] roles = { "Admin", "Maestro", "Alumno" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2. Crear Usuario Administrador por defecto
        var adminEmail = "admin@escuela.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new UsuarioPersonalizado
            {
                UserName = adminEmail,
                Email = adminEmail,
                NombreCompleto = "Administrador Sistema",
                Rol = "Admin",
                EmailConfirmed = true
            };
            // Contraseña temporal: Admin123!
            await userManager.CreateAsync(adminUser, "Admin123!");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}