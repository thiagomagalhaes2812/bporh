using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Quality.BpoRh.Infrastructure.Identity
{
    // Gera o ClaimsPrincipal incluindo claims dos cargos (roles)
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        private readonly RoleManager<AppRole> _roleManager;

        public AppClaimsPrincipalFactory(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor)
        {
            _roleManager = roleManager;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            var roles = await UserManager.GetRolesAsync(user);
            foreach (var roleName in roles)
            {
                var role = await _roleManager.FindByNameAsync(roleName);
                if (role is null) continue;

                // adiciona as claims de permissão do cargo
                var roleClaims = await _roleManager.GetClaimsAsync(role);
                foreach (var rc in roleClaims.Where(c => c.Type == PermissionConstants.ClaimType))
                    identity.AddClaim(rc);
            }

            return identity;
        }
    }
}
