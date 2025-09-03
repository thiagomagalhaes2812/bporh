using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain.Financeiro;
using Quality.BpoRh.Infrastructure.Persistence;
using Quality.BpoRh.Web.Areas.Financeiro.Models;

namespace Quality.BpoRh.Web.Areas.Financeiro.Controllers
{
    [Area("Financeiro")]
    public class ClientePlanosController : Controller
    {
        private readonly AppDbContext _db;

        public ClientePlanosController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Novo(Guid clienteId)
        {
            ViewBag.Cliente = await _db.Clientes.FindAsync(clienteId);
            ViewBag.Planos = await _db.Planos.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync();
            ViewBag.Adicionais = await _db.PlanosAdicionais.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync();
            return View(new ClientePlanoCreateVm { ClienteId = clienteId });
        }

        [HttpPost]
        public async Task<IActionResult> Novo(ClientePlanoCreateVm vm)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Cliente = await _db.Clientes.FindAsync(vm.ClienteId);
                ViewBag.Planos = await _db.Planos.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync();
                ViewBag.Adicionais = await _db.PlanosAdicionais.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync();
                return View(vm);
            }

            var contrato = new ClientePlano
            {
                Id = Guid.NewGuid(),
                ClienteId = vm.ClienteId,
                PlanoId = vm.PlanoId,
                InicioVigencia = vm.InicioVigencia,
                Status = StatusContrato.Ativo
            };

            _db.ClientePlanos.Add(contrato);
            await _db.SaveChangesAsync();

            if (vm.Adicionais?.Any() == true)
            {
                foreach (var add in vm.Adicionais.Where(a => a.PlanoAdicionalId != Guid.Empty))
                {
                    _db.ClientePlanoAdicionais.Add(new ClientePlanoAdicional
                    {
                        Id = Guid.NewGuid(),
                        ClientePlanoId = contrato.Id,
                        PlanoAdicionalId = add.PlanoAdicionalId,
                        Quantidade = add.Quantidade
                    });
                }
                await _db.SaveChangesAsync();
            }

            TempData["ok"] = "Plano associado ao cliente.";
            return RedirectToAction("Detalhes", "ClientesContratos", new { area = "Financeiro", id = contrato.Id });
        }
    }
}
