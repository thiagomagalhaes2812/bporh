using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain.Financeiro;
using Quality.BpoRh.Infrastructure.Persistence;

namespace Quality.BpoRh.Web.Areas.Financeiro.Controllers
{
    [Area("Financeiro")]
    public class PlanosController : Controller
    {
        private readonly AppDbContext _db;

        public PlanosController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Planos
                .Include(p => p.Itens)
                .Include(p => p.Faixas)
                .ToListAsync();
            return View(list);
        }

        public IActionResult Create() => View(new Plano { Ativo = true });

        [HttpPost]
        public async Task<IActionResult> Create(Plano p)
        {
            if (!ModelState.IsValid) return View(p);
            p.Id = Guid.NewGuid();
            _db.Planos.Add(p);
            await _db.SaveChangesAsync();
            TempData["ok"] = "Plano criado. Agora adicione Itens e Faixas.";
            return RedirectToAction(nameof(Edit), new { id = p.Id });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var p = await _db.Planos
                .Include(x => x.Itens)
                .Include(x => x.Faixas)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, Plano p)
        {
            var existing = await _db.Planos.FindAsync(id);
            if (existing == null) return NotFound();

            if (!ModelState.IsValid) return View(p);

            existing.Nome = p.Nome;
            existing.Descricao = p.Descricao;
            existing.Ativo = p.Ativo;
            await _db.SaveChangesAsync();

            TempData["ok"] = "Plano atualizado.";
            return RedirectToAction(nameof(Edit), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> AddItem(Guid id, string nome, string? observacao)
        {
            var p = await _db.Planos.FindAsync(id);
            if (p == null) return NotFound();

            _db.PlanoItens.Add(new PlanoItem { Id = Guid.NewGuid(), PlanoId = id, Nome = nome, Observacao = observacao });
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Edit), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(Guid id, Guid itemId)
        {
            var item = await _db.PlanoItens.FindAsync(itemId);
            if (item != null) _db.PlanoItens.Remove(item);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Edit), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> AddFaixa(Guid id, int min, int? max, decimal valorMensal)
        {
            var p = await _db.Planos.FindAsync(id);
            if (p == null) return NotFound();

            _db.PlanoFaixas.Add(new PlanoPrecoFaixa
            {
                Id = Guid.NewGuid(),
                PlanoId = id,
                MinFuncionarios = min,
                MaxFuncionarios = max,
                ValorMensal = valorMensal
            });
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Edit), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFaixa(Guid id, Guid faixaId)
        {
            var f = await _db.PlanoFaixas.FindAsync(faixaId);
            if (f != null) _db.PlanoFaixas.Remove(f);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Edit), new { id });
        }
    }
}
