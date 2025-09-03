using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Infrastructure.Persistence;
using Quality.BpoRh.Infrastructure.Services.Financeiro;
using Quality.BpoRh.Domain.Financeiro;

namespace Quality.BpoRh.Web.Areas.Financeiro.Controllers
{
    [Area("Financeiro")]
    public class AcompanhamentoController : Controller
    {
        private readonly AppDbContext _db;
        private readonly AcompanhamentoService _svc;

        public AcompanhamentoController(AppDbContext db, AcompanhamentoService svc)
        {
            _db = db; _svc = svc;
        }

        public async Task<IActionResult> Index(int? ano, int? mes)
        {
            var today = DateTime.Today;
            var a = ano ?? today.Year;
            var m = mes ?? today.Month;

            var list = await _db.LancamentosMensais
                .Include(l => l.ClientePlano).ThenInclude(cp => cp.Cliente)
                .Include(l => l.ClientePlano).ThenInclude(cp => cp.Plano)
                .Where(l => l.Ano == a && l.Mes == m)
                .OrderBy(l => l.ClientePlano.Cliente.NomeRazao)
                .ToListAsync();

            ViewBag.Ano = a; ViewBag.Mes = m;
            ViewBag.TotalPrevisto = list.Sum(x => x.ValorPrevisto);
            ViewBag.TotalPago = list.Where(x => x.Status == StatusLancamento.Pago).Sum(x => x.ValorPago ?? 0m);
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Gerar(int ano, int mes)
        {
            var qtd = await _svc.GerarCompetenciaAsync(ano, mes);
            TempData["ok"] = $"{qtd} lançamento(s) gerado(s) para {mes:D2}/{ano}.";
            return RedirectToAction(nameof(Index), new { ano, mes });
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var l = await _db.LancamentosMensais
                .Include(x => x.ClientePlano).ThenInclude(cp => cp.Cliente)
                .Include(x => x.ClientePlano).ThenInclude(cp => cp.Plano)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (l == null) return NotFound();
            return View(l);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, decimal? valorPago, DateTime? dataPagamento, string? observacao, StatusLancamento status)
        {
            var l = await _db.LancamentosMensais.FindAsync(id);
            if (l == null) return NotFound();

            l.ValorPago = valorPago;
            l.DataPagamento = dataPagamento;
            l.Observacao = observacao;
            l.Status = status;

            await _db.SaveChangesAsync();
            TempData["ok"] = "Lançamento atualizado.";
            return RedirectToAction(nameof(Index), new { ano = l.Ano, mes = l.Mes });
        }
    }
}
