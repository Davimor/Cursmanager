using Microsoft.AspNetCore.Identity;
using Cursmanager.Models;
using Microsoft.EntityFrameworkCore;

namespace Cursmanager.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
    {
        // Gestores de roles y usuarios
        var userManager = service.GetRequiredService<UserManager<UsuarioPersonalizado>>();
        var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();

        // 1. Crear Roles si no existen
        string[] roles = { "Admin", "Catequista", "Parroco", "Alumno" };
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

    public static async Task SeedEtapas(ApplicationDbContext context)
    {
        // 1. Si ya hay etapas, no hacemos nada
        if (await context.Etapas.AnyAsync()) return;

        // 2. Creamos las etapas base
        var etapas = new List<Etapa>
        {
            // BLOQUE COMUNIÓN (Escala de Azules)
            new Etapa { Nombre = "1º Comunión", Color = "#6ea8fe" }, // Azul claro
            new Etapa { Nombre = "2º Comunión", Color = "#0d6efd" }, // Azul base (Primary)
            new Etapa { Nombre = "3º Comunión", Color = "#0a58ca" }, // Azul oscuro

            // BLOQUE CONFIRMACIÓN (Escala de Verdes)
            new Etapa { Nombre = "1º Confirmación", Color = "#20c997" }, // Verde turquesa
            new Etapa { Nombre = "2º Confirmación", Color = "#198754" }  // Verde base (Success)
        };

        await context.Etapas.AddRangeAsync(etapas);
        await context.SaveChangesAsync();
    }
}