using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Quality.BpoRh.Infrastructure.Identity;

namespace Quality.BpoRh.Web.Controllers.Admin
{
    [Authorize(Policy = PermissionConstants.RolesManage)]
    [Route("admin/roles")]
    public class RolesController : Controller
    {
        private const string VIEWS = "~/Views/Admin/Roles/"; // <<==== raiz das views
        private readonly RoleManager<AppRole> _roleMgr;

        public RolesController(RoleManager<AppRole> roleMgr)
        {
            _roleMgr = roleMgr;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            var roles = _roleMgr.Roles.OrderBy(r => r.Name).ToList();
            return View(VIEWS + "Index.cshtml", roles);
        }

        // ----- CREATE -----
        public class CreateVm
        {
            [Required, MinLength(3)] public string Name { get; set; } = "";
        }

        [HttpGet("create")]
        public IActionResult Create() => View(VIEWS + "Create.cshtml", new CreateVm());

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVm vm)
        {
            if (!ModelState.IsValid) return View(VIEWS + "Create.cshtml", vm);
            if (await _roleMgr.RoleExistsAsync(vm.Name))
            {
                ModelState.AddModelError(string.Empty, "Já existe um cargo com esse nome.");
                return View(VIEWS + "Create.cshtml", vm);
            }
            var res = await _roleMgr.CreateAsync(new AppRole(vm.Name));
            if (!res.Succeeded)
            {
                foreach (var e in res.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(VIEWS + "Create.cshtml", vm);
            }
            TempData["ok"] = "Cargo criado.";
            return RedirectToAction(nameof(Index));
        }

        // ----- EDIT (renomear) -----
        public class EditVm
        {
            public Guid Id { get; set; }
            [Required, MinLength(3)] public string Name { get; set; } = "";
        }

        [HttpGet("{id:guid}/edit")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var r = await _roleMgr.FindByIdAsync(id.ToString());
            if (r is null) return NotFound();
            return View(VIEWS + "Edit.cshtml", new EditVm { Id = r.Id, Name = r.Name! });
        }

        [HttpPost("{id:guid}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EditVm vm)
        {
            if (!ModelState.IsValid) return View(VIEWS + "Edit.cshtml", vm);
            var r = await _roleMgr.FindByIdAsync(id.ToString());
            if (r is null) return NotFound();

            if (string.Equals(r.Name, PermissionConstants.SystemAdmin, StringComparison.OrdinalIgnoreCase))
            {
                TempData["err"] = "Não é permitido renomear o cargo SystemAdmin.";
                return RedirectToAction(nameof(Index));
            }

            r.Name = vm.Name;
            var res = await _roleMgr.UpdateAsync(r);
            if (!res.Succeeded)
            {
                foreach (var e in res.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(VIEWS + "Edit.cshtml", vm);
            }
            TempData["ok"] = "Cargo atualizado.";
            return RedirectToAction(nameof(Index));
        }

        // ----- CLAIMS (permissões) -----
        public class ClaimsVm
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = "";
            public string[] AllPerms { get; set; } = PermissionConstants.All;
            public HashSet<string> Selected { get; set; } = new();
        }

        [HttpGet("{id:guid}/claims")]
        public async Task<IActionResult> Claims(Guid id)
        {
            var r = await _roleMgr.FindByIdAsync(id.ToString());
            if (r is null) return NotFound();
            var claims = await _roleMgr.GetClaimsAsync(r);
            return View(VIEWS + "Claims.cshtml", new ClaimsVm
            {
                Id = r.Id,
                Name = r.Name!,
                Selected = claims.Where(c => c.Type == PermissionConstants.ClaimType).Select(c => c.Value).ToHashSet()
            });
        }

        [HttpPost("{id:guid}/claims")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Claims(Guid id, [FromForm] string[]? selected)
        {
            var r = await _roleMgr.FindByIdAsync(id.ToString());
            if (r is null) return NotFound();

            var curr = (await _roleMgr.GetClaimsAsync(r))
                .Where(c => c.Type == PermissionConstants.ClaimType)
                .Select(c => c.Value)
                .ToHashSet();

            var target = selected?.ToHashSet() ?? new HashSet<string>();

            var toAdd = target.Except(curr).ToList();
            var toRemove = curr.Except(target).ToList();

            foreach (var p in toAdd)
                await _roleMgr.AddClaimAsync(r, new Claim(PermissionConstants.ClaimType, p));

            foreach (var p in toRemove)
                await _roleMgr.RemoveClaimAsync(r, new Claim(PermissionConstants.ClaimType, p));

            TempData["ok"] = "Permissões atualizadas.";
            return RedirectToAction(nameof(Index));
        }
    }
}
