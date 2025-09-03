using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace Quality.BpoRh.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.Database.MigrateAsync();

            // 1) Roles
            var roles = new[]
            {
                PermissionConstants.SystemAdmin,
                PermissionConstants.QualityRH,
                PermissionConstants.ClientAdmin,
                PermissionConstants.ClientRH,
                PermissionConstants.ClientEmployee
            };

            foreach (var r in roles)
                if (!await roleMgr.RoleExistsAsync(r))
                    await roleMgr.CreateAsync(new AppRole(r));

            // 2) Claims de permissão por role
            async Task EnsureRoleClaimsAsync(string roleName, params string[] perms)
            {
                var role = await roleMgr.FindByNameAsync(roleName);
                if (role is null)
                    throw new InvalidOperationException($"Role '{roleName}' not found during seeding.");

                var existing = await roleMgr.GetClaimsAsync(role);
                foreach (var p in perms.Distinct())
                {
                    if (!existing.Any(c => c.Type == PermissionConstants.ClaimType && c.Value == p))
                        await roleMgr.AddClaimAsync(role, new Claim(PermissionConstants.ClaimType, p));
                }
            }

            await EnsureRoleClaimsAsync(PermissionConstants.SystemAdmin, PermissionConstants.All);
            await EnsureRoleClaimsAsync(PermissionConstants.QualityRH, PermissionConstants.VacancyRead, PermissionConstants.VacancyWrite);
            await EnsureRoleClaimsAsync(PermissionConstants.ClientAdmin, PermissionConstants.UsersManage, PermissionConstants.VacancyRead, PermissionConstants.VacancyWrite);
            await EnsureRoleClaimsAsync(PermissionConstants.ClientRH, PermissionConstants.VacancyRead, PermissionConstants.VacancyWrite);
            await EnsureRoleClaimsAsync(PermissionConstants.ClientEmployee, PermissionConstants.VacancyRead);

            // 3) Usuário admin inicial
            var adminEmail = "admin@quality.local";
            var admin = await userMgr.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                var pwd = Environment.GetEnvironmentVariable("BPO_ADMIN_PASSWORD");
                if (string.IsNullOrWhiteSpace(pwd))
                    pwd = "ChangeMe!123"; // troque via variável de ambiente em produção

                admin = new AppUser
                {
                    Id = Guid.NewGuid(),
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    DisplayName = "Admin Quality",
                    IsInternal = true,
                    TenantId = null
                };

                var create = await userMgr.CreateAsync(admin, pwd);
                if (!create.Succeeded)
                    throw new Exception("Falha ao criar usuário admin: " + string.Join(" | ", create.Errors.Select(e => e.Description)));
            }

            if (!await userMgr.IsInRoleAsync(admin, PermissionConstants.SystemAdmin))
                await userMgr.AddToRoleAsync(admin, PermissionConstants.SystemAdmin);
        }
    }
}
