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

    public static async Task SeedEtapas(ApplicationDbContext context)
    {
        // 1. Si ya hay etapas, no hacemos nada
        if (await context.Etapas.AnyAsync()) return;

        // 2. Creamos las etapas base
        var etapas = new List<Etapa>
        {
            //new Etapa { Nombre = "Despertar", Color = "#ffc107" },
            new Etapa { Nombre = "Comunión", Color = "#0d6efd" },
            //new Etapa { Nombre = "Post-Comunión", Color = "#6610f2" },
            new Etapa { Nombre = "Confirmación", Color = "#198754" }
        };

        await context.Etapas.AddRangeAsync(etapas);
        await context.SaveChangesAsync();

        // 3. OPCIONAL: Asignar las clases que quedaron "huérfanas" a la etapa Comunión
        var etapaComunion = await context.Etapas.FirstAsync(e => e.Nombre == "Comunión");
        var clasesSinEtapa = await context.Clases.Where(c => c.EtapaId == null).ToListAsync();

        foreach (var clase in clasesSinEtapa)
        {
            clase.EtapaId = etapaComunion.Id;
        }

        await context.SaveChangesAsync();
    }
}