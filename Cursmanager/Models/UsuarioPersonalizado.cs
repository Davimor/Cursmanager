using Microsoft.AspNetCore.Identity;

namespace Cursmanager.Models
{
    public class UsuarioPersonalizado : IdentityUser
    {
        public string NombreCompleto { get; set; }
        public string Rol { get; set; } 
    }
}