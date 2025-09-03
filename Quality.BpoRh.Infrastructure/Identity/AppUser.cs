using Microsoft.AspNetCore.Identity;

namespace Quality.BpoRh.Infrastructure.Identity
{
    public class AppUser : IdentityUser<Guid>
    {
        public Guid? TenantId { get; set; }          // Cliente ao qual o usuário pertence (null = interno Quality)
        public string? DisplayName { get; set; }     // Nome para exibição
        public bool IsInternal { get; set; }         // Usuário interno (Quality BPO)
    }
}
