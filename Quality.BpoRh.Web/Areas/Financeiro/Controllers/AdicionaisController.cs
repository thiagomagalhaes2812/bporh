using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain.Financeiro;
using Quality.BpoRh.Infrastructure.Persistence;

namespace Quality.BpoRh.Web.Areas.Financeiro.Controllers
{
    [Area("Financeiro")]
    public class AdicionaisController : Controller
    {
        private readonly AppDbContext _db;
        public AdicionaisController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.PlanosAdicionais.OrderBy(a => a.Nome).ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View(new PlanoAdicional { Ativo = true });

        [HttpPost]
        public async Task<IActionResult> Create(PlanoAdicional a)
        {
            if (!ModelState.IsValid) return View(a);
            a.Id = Guid.NewGuid();
            _db.PlanosAdicionais.Add(a);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Adicional criado.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var a = await _db.PlanosAdicionais.FindAsync(id);
            if (a == null) return NotFound();
            return View(a);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, PlanoAdicional vm)
        {
            var a = await _db.PlanosAdicionais.FindAsync(id);
            if (a == null) return NotFound();

            if (!ModelState.IsValid) return View(vm);

            a.Nome = vm.Nome;
            a.Descricao = vm.Descricao;
            a.PrecoPorFuncionario = vm.PrecoPorFuncionario;
            a.ValorBase = vm.ValorBase;
            a.Ativo = vm.Ativo;

            await _db.SaveChangesAsync();
            TempData["ok"] = "Adicional atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var a = await _db.PlanosAdicionais.FindAsync(id);
            if (a == null) return NotFound();
            _db.PlanosAdicionais.Remove(a);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Adicional removido.";
            return RedirectToAction(nameof(Index));
        }
    }
}
