using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quality.BpoRh.Infrastructure.Identity; // AppUser / AppRole

namespace Quality.BpoRh.Web.Services
{
    /// <summary>
    /// Inicializa as ROLES necessárias ao menu e garante um usuário admin.
    /// Idempotente: pode rodar em toda inicialização sem problema.
    /// </summary>
    public static class RoleMenuSeeder
    {
        public static async Task EnsureRolesAndAdminAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();

            // Pega serviços de forma "opcional" pra não derrubar a app se Identity não estiver configurado.
            var roleManager = scope.ServiceProvider.GetService<RoleManager<AppRole>>();
            var userManager = scope.ServiceProvider.GetService<UserManager<AppUser>>();
            var config      = scope.ServiceProvider.GetService<IConfiguration>();

            if (roleManager == null || userManager == null || config == null)
            {
                Console.WriteLine("[Seed] Identity não configurado (RoleManager/AppRole ou UserManager/AppUser ausentes). Pulando seed de roles/usuário.");
                return;
            }

            var roles = new[] { "Admin", "RH", "Lideranca" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var createRole = await roleManager.CreateAsync(new AppRole { Name = role });
                    if (!createRole.Succeeded)
                    {
                        var msg = string.Join("; ", createRole.Errors.Select(e => $"{e.Code}:{e.Description}"));
                        throw new InvalidOperationException("Falha ao criar role '" + role + "': " + msg);
                    }
                }
            }

            var adminEmail = config["Seed:Admin:Email"]
                             ?? Environment.GetEnvironmentVariable("BPO_ADMIN_EMAIL")
                             ?? "admin@quality.local";

            var adminPassword = Environment.GetEnvironmentVariable("BPO_ADMIN_PASSWORD")
                                ?? config["Seed:Admin:Password"]
                                ?? "ChangeMe!123";

            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var create = await userManager.CreateAsync(admin, adminPassword);
                if (!create.Succeeded)
                {
                    var msg = string.Join("; ", create.Errors.Select(e => $"{e.Code}:{e.Description}"));
                    throw new InvalidOperationException("Falha ao criar usuário admin: " + msg);
                }
            }

            foreach (var role in roles)
            {
                if (!await userManager.IsInRoleAsync(admin, role))
                {
                    var add = await userManager.AddToRoleAsync(admin, role);
                    if (!add.Succeeded)
                    {
                        var msg = string.Join("; ", add.Errors.Select(e => $"{e.Code}:{e.Description}"));
                        throw new InvalidOperationException($"Falha ao adicionar '{adminEmail}' na role '{role}': " + msg);
                    }
                }
            }
        }
    }
}
