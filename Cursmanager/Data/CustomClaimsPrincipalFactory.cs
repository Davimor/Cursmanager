using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using Cursmanager.Models;

namespace Cursmanager.Data
{

    public class CustomClaimsPrincipalFactory : UserClaimsPrincipalFactory<UsuarioPersonalizado, IdentityRole>
    {
        public CustomClaimsPrincipalFactory(
            UserManager<UsuarioPersonalizado> userManager,
            RoleManager<IdentityRole> roleManager, // <--- Añadimos esto
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor) // <--- Pasamos el roleManager
        { }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(UsuarioPersonalizado user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            // 1. Sobreescribimos el claim de Nombre para que use NombreCompleto en lugar del Email
            if (!string.IsNullOrEmpty(user.NombreCompleto))
            {
                // Eliminamos el claim de nombre por defecto si existe para evitar duplicados
                var existingNameClaim = identity.FindFirst(ClaimTypes.Name);
                if (existingNameClaim != null) identity.RemoveClaim(existingNameClaim);

                // Añadimos tu NombreCompleto como el nombre oficial de la identidad
                identity.AddClaim(new Claim(ClaimTypes.Name, user.NombreCompleto));
            }

            // 2. Mantenemos el Rol (esto ya lo tenías)
            if (!string.IsNullOrEmpty(user.Rol))
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, user.Rol));
            }

            return identity;
        }


    }
}
