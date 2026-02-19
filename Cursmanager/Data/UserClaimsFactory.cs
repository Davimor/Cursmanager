using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using Cursmanager.Models;

namespace Cursmanager.Data
{

    public class MyUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<UsuarioPersonalizado, IdentityRole>
    {
        public MyUserClaimsPrincipalFactory(
            UserManager<UsuarioPersonalizado> userManager,
            RoleManager<IdentityRole> roleManager, // <--- Añadimos esto
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor) // <--- Pasamos el roleManager
        { }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(UsuarioPersonalizado user)
        {
            // 1. Generamos los claims base (aquí ya entran los roles de la tabla AspNetUserRoles)
            var identity = await base.GenerateClaimsAsync(user);

            // 2. Si además tienes algo en tu columna manual 'Rol', lo añadimos también
            if (!string.IsNullOrEmpty(user.Rol))
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, user.Rol));
            }

            return identity;
        }
    }
}
