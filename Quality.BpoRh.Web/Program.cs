using Microsoft.AspNetCore.Identity;
using Quality.BpoRh.Application;
using Quality.BpoRh.Infrastructure.Identity;
using Quality.BpoRh.Infrastructure.Services;
using Quality.BpoRh.Infrastructure.Services.Financeiro;
using Quality.BpoRh.Infrastructure.Persistence; // AppDbContext correto

var builder = WebApplication.CreateBuilder(args);

// DbContext
var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(cs));

// ?? Alias: resolve o tipo ANTIGO para o NOVO (garante subir agora)
builder.Services.AddScoped<Quality.BpoRh.Infrastructure.Persistence.AppDbContext>(sp =>
    sp.GetRequiredService<Quality.BpoRh.Infrastructure.Persistence.AppDbContext>());

// Identity
builder.Services
    .AddIdentity<AppUser, AppRole>(opt =>
    {
        opt.SignIn.RequireConfirmedAccount = false;
        opt.User.RequireUniqueEmail = true;
        opt.Password.RequiredLength = 8;
        opt.Password.RequireNonAlphanumeric = false;
        opt.Password.RequireUppercase = true;
        opt.Password.RequireDigit = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IUserClaimsPrincipalFactory<AppUser>, AppClaimsPrincipalFactory>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/account/login";
    o.AccessDeniedPath = "/account/denied";
});

// Policies por permissão
builder.Services.AddAuthorization(options =>
{
    foreach (var p in PermissionConstants.All)
        options.AddPolicy(p, policy => policy.RequireClaim(PermissionConstants.ClaimType, p));
});

// Serviços
builder.Services.AddScoped<IVacancyService, VacancyService>();
builder.Services.AddScoped<AcompanhamentoService>();

// MVC + Swagger
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed infra
try { await Quality.BpoRh.Infrastructure.Identity.IdentitySeeder.SeedAsync(app.Services); }
catch (Exception ex) { app.Logger.LogError(ex, "[Startup] IdentitySeeder"); }

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Raiz -> Login
app.MapGet("/", (HttpContext http) =>
{
    if (http.User?.Identity?.IsAuthenticated == true) return Results.Redirect("/home");
    return Results.Redirect("/account/login");
});

// Rotas de áreas + Financeiro forte + default
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapAreaControllerRoute(name: "financeiro", areaName: "Financeiro", pattern: "Financeiro/{controller=Clientes}/{action=Index}/{id?}");
app.MapControllerRoute(name: "financeiro_clientes_strong", pattern: "Financeiro/Clientes/{action=Index}/{id?}", defaults: new { area = "Financeiro", controller = "Clientes" });
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

// Redirecionamentos amigáveis
app.MapGet("/Clientes", () => Results.Redirect("/Financeiro/Clientes", false));
app.MapGet("/Planos", () => Results.Redirect("/Financeiro/Planos", false));
app.MapGet("/Adicionais", () => Results.Redirect("/Financeiro/Adicionais", false));
app.MapGet("/Acompanhamento", () => Results.Redirect("/Financeiro/Acompanhamento", false));

// Seed do menu/roles
try { await Quality.BpoRh.Web.Services.RoleMenuSeeder.EnsureRolesAndAdminAsync(app.Services); }
catch (Exception ex) { app.Logger.LogError(ex, "[Startup] RoleMenuSeeder"); }

app.Run();
