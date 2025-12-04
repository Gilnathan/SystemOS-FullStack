using Microsoft.AspNetCore.Identity;

namespace BackEnd.Models
{
    // Herdamos de IdentityUser para aproveitar tudo que já existe (Id, Email, PasswordHash, etc)
    public class ApplicationUser : IdentityUser
    {
        // Aqui você pode adicionar campos personalizados no futuro
        // Exemplo: public string? FullName { get; set; }
    }
}