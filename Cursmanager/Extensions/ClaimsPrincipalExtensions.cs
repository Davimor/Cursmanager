using System.Security.Claims;

public static class ClaimsPrincipalExtensions
{
    public static string GetFullName(this ClaimsPrincipal user)
    {
        if (user.Identity.IsAuthenticated)
        {
            // Busca el claim que inyectamos arriba
            return user.FindFirst(ClaimTypes.Name)?.Value ?? user.Identity.Name;
        }
        return "";
    }
}