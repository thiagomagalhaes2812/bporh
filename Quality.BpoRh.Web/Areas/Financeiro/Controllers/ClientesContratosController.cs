using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Infrastructure.Persistence;
using Quality.BpoRh.Domain.Financeiro;

namespace Quality.BpoRh.Web.Areas.Financeiro.Controllers
{
    [Area("Financeiro")]
    public class ClientesContratosController : Controller
    {
        private readonly AppDbContext _db;
        public ClientesContratosController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Detalhes(Guid id)
        {
            var cp = await _db.ClientePlanos
                .Include(c => c.Cliente)
                .Include(c => c.Plano).ThenInclude(p => p.Itens)
                .Include(c => c.Adicionais).ThenInclude(a => a.PlanoAdicional)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cp == null) return NotFound();
            return View(cp);
        }

        [HttpPost]
        public async Task<IActionResult> AlterarStatus(Guid id, StatusContrato status)
        {
            var cp = await _db.ClientePlanos.FindAsync(id);
            if (cp == null) return NotFound();
            cp.Status = status;
            await _db.SaveChangesAsync();
            TempData["ok"] = "Status do contrato atualizado.";
            return RedirectToAction(nameof(Detalhes), new { id });
        }
    }
}
