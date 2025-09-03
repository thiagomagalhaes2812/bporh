using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // AsNoTracking/ToListAsync
using Quality.BpoRh.Infrastructure.Identity;

namespace Quality.BpoRh.Web.Controllers.Admin
{
    [Authorize(Policy = PermissionConstants.UsersManage)]
    [Route("admin/users")]
    public class UsersController : Controller
    {
        private const string VIEWS = "~/Views/Admin/Users/"; // <<==== raiz das views
        private readonly UserManager<AppUser> _userMgr;
        private readonly RoleManager<AppRole> _roleMgr;

        public UsersController(UserManager<AppUser> userMgr, RoleManager<AppRole> roleMgr)
        {
            _userMgr = userMgr;
            _roleMgr = roleMgr;
        }

        public class ListVm
        {
            public string? Q { get; set; }
            public List<Row> Items { get; set; } = new();
            public class Row
            {
                public Guid Id { get; set; }
                public string Email { get; set; } = "";
                public string? DisplayName { get; set; }
                public bool EmailConfirmed { get; set; }
                public bool IsInternal { get; set; }
                public Guid? TenantId { get; set; }
                public List<string> Roles { get; set; } = new();
            }
        }

        [HttpGet("")]
        public async Task<IActionResult> Index([FromQuery] string? q)
        {
            var query = _userMgr.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(u =>
                    (u.Email != null && u.Email.Contains(q)) ||
                    ((u.DisplayName ?? string.Empty).Contains(q)));
            }

            var userList = await query.OrderBy(u => u.Email).ToListAsync();

            var list = new ListVm { Q = q };
            foreach (var u in userList)
            {
                var roles = await _userMgr.GetRolesAsync(u);
                list.Items.Add(new ListVm.Row
                {
                    Id = u.Id,
                    Email = u.Email ?? u.UserName ?? "",
                    DisplayName = u.DisplayName,
                    EmailConfirmed = u.EmailConfirmed,
                    IsInternal = u.IsInternal,
                    TenantId = u.TenantId,
                    Roles = roles.ToList()
                });
            }

            return View(VIEWS + "Index.cshtml", list);
        }

        // ----- CREATE -----
        public class CreateVm
        {
            [Required, EmailAddress] public string Email { get; set; } = "";
            [Required, MinLength(8)] public string Password { get; set; } = "";
            public string? DisplayName { get; set; }
            public bool IsInternal { get; set; }
            public string? TenantId { get; set; }
            public List<string> AllRoles { get; set; } = new();
            public string[] SelectedRoles { get; set; } = Array.Empty<string>();
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            var vm = new CreateVm { AllRoles = _roleMgr.Roles.Select(r => r.Name!).OrderBy(n => n).ToList() };
            return View(VIEWS + "Create.cshtml", vm);
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVm vm)
        {
            vm.AllRoles = _roleMgr.Roles.Select(r => r.Name!).OrderBy(n => n).ToList();
            if (!ModelState.IsValid) return View(VIEWS + "Create.cshtml", vm);

            Guid? tenantId = null;
            if (!string.IsNullOrWhiteSpace(vm.TenantId) && Guid.TryParse(vm.TenantId, out var parsed))
                tenantId = parsed;

            var user = new AppUser
            {
                Id = Guid.NewGuid(),
                UserName = vm.Email,
                Email = vm.Email,
                EmailConfirmed = true,
                DisplayName = vm.DisplayName,
                IsInternal = vm.IsInternal,
                TenantId = tenantId
            };

            var createResult = await _userMgr.CreateAsync(user, vm.Password);
            if (!createResult.Succeeded)
            {
                foreach (var e in createResult.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(VIEWS + "Create.cshtml", vm);
            }

            foreach (var role in vm.SelectedRoles.Distinct())
                if (await _roleMgr.RoleExistsAsync(role))
                    await _userMgr.AddToRoleAsync(user, role);

            TempData["ok"] = "Usuário criado.";
            return RedirectToAction(nameof(Index));
        }

        // ----- EDIT -----
        public class EditVm
        {
            public Guid Id { get; set; }
            [Required, EmailAddress] public string Email { get; set; } = "";
            public string? DisplayName { get; set; }
            public bool IsInternal { get; set; }
            public string? TenantId { get; set; }
            public List<string> AllRoles { get; set; } = new();
            public string[] SelectedRoles { get; set; } = Array.Empty<string>();
        }

        [HttpGet("{id:guid}/edit")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var u = await _userMgr.FindByIdAsync(id.ToString());
            if (u is null) return NotFound();

            var roles = await _userMgr.GetRolesAsync(u);
            return View(VIEWS + "Edit.cshtml", new EditVm
            {
                Id = u.Id,
                Email = u.Email ?? u.UserName ?? "",
                DisplayName = u.DisplayName,
                IsInternal = u.IsInternal,
                TenantId = u.TenantId?.ToString(),
                AllRoles = _roleMgr.Roles.Select(r => r.Name!).OrderBy(n => n).ToList(),
                SelectedRoles = roles.ToArray()
            });
        }

        [HttpPost("{id:guid}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EditVm vm)
        {
            vm.AllRoles = _roleMgr.Roles.Select(r => r.Name!).OrderBy(n => n).ToList();
            if (!ModelState.IsValid) return View(VIEWS + "Edit.cshtml", vm);

            var u = await _userMgr.FindByIdAsync(id.ToString());
            if (u is null) return NotFound();

            u.Email = vm.Email;
            u.UserName = vm.Email;
            u.DisplayName = vm.DisplayName;
            u.IsInternal = vm.IsInternal;
            u.TenantId = (!string.IsNullOrWhiteSpace(vm.TenantId) && Guid.TryParse(vm.TenantId, out var t)) ? t : null;

            var update = await _userMgr.UpdateAsync(u);
            if (!update.Succeeded)
            {
                foreach (var e in update.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(VIEWS + "Edit.cshtml", vm);
            }

            var currentRoles = await _userMgr.GetRolesAsync(u);
            var toAdd = vm.SelectedRoles.Except(currentRoles).ToList();
            var toRemove = currentRoles.Except(vm.SelectedRoles).ToList();

            if (toAdd.Any())
                await _userMgr.AddToRolesAsync(u, toAdd);
            if (toRemove.Any())
                await _userMgr.RemoveFromRolesAsync(u, toRemove);

            TempData["ok"] = "Usuário atualizado.";
            return RedirectToAction(nameof(Index));
        }

        // ----- Reset Password -----
        public class ResetPasswordVm
        {
            public Guid Id { get; set; }
            [Required, MinLength(8)] public string NewPassword { get; set; } = "";
        }

        [HttpGet("{id:guid}/reset-password")]
        public async Task<IActionResult> ResetPassword(Guid id)
        {
            var u = await _userMgr.FindByIdAsync(id.ToString());
            if (u is null) return NotFound();
            return View(VIEWS + "ResetPassword.cshtml", new ResetPasswordVm { Id = u.Id });
        }

        [HttpPost("{id:guid}/reset-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(Guid id, ResetPasswordVm vm)
        {
            if (!ModelState.IsValid) return View(VIEWS + "ResetPassword.cshtml", vm);
            var u = await _userMgr.FindByIdAsync(id.ToString());
            if (u is null) return NotFound();

            var token = await _userMgr.GeneratePasswordResetTokenAsync(u);
            var res = await _userMgr.ResetPasswordAsync(u, token, vm.NewPassword);
            if (!res.Succeeded)
            {
                foreach (var e in res.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(VIEWS + "ResetPassword.cshtml", vm);
            }

            TempData["ok"] = "Senha redefinida.";
            return RedirectToAction(nameof(Index));
        }

        // ----- Delete -----
        [HttpPost("{id:guid}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var u = await _userMgr.FindByIdAsync(id.ToString());
            if (u is null) return NotFound();
            if ((u.Email ?? "").Equals("admin@quality.local", StringComparison.OrdinalIgnoreCase))
            {
                TempData["err"] = "Não é permitido excluir o admin padrão.";
                return RedirectToAction(nameof(Index));
            }

            var res = await _userMgr.DeleteAsync(u);
            TempData[res.Succeeded ? "ok" : "err"] = res.Succeeded ? "Usuário excluído." : string.Join(" | ", res.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }
    }
}
