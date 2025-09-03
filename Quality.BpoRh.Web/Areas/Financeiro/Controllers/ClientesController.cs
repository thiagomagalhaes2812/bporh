using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain.Financeiro;
using Quality.BpoRh.Infrastructure.Persistence;
using Quality.BpoRh.Web.Areas.Financeiro.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Quality.BpoRh.Web.Areas.Financeiro.Controllers
{
    [Area("Financeiro")]
    public class ClientesController : Controller
    {
        private readonly AppDbContext _db;

        public ClientesController(AppDbContext db) => _db = db;

        // GET: /Financeiro/Clientes
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lista = await _db.Set<Cliente>()
                                 .AsNoTracking()
                                 .OrderBy(c => c.NomeRazao)
                                 .ToListAsync();
            return View(lista);
        }

        // GET: /Financeiro/Clientes/Create
        [HttpGet]
        public IActionResult Create()
        {
            var vm = new ClienteCreateVm();
            return View(vm);
        }

        // POST: /Financeiro/Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteCreateVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var c = new Cliente
            {
                Id = Guid.NewGuid(),
                DocumentoTipo = vm.DocumentoTipo,
                Documento = vm.Documento,
                NomeRazao = vm.NomeRazao,
                QuantidadeClientes = vm.QuantidadeClientes,
                QuantidadeFuncionarios = vm.QuantidadeFuncionarios,
                Endereco = new Endereco
                {
                    Logradouro = vm.Logradouro,
                    Numero = vm.Numero,
                    Complemento = vm.Complemento,
                    Bairro = vm.Bairro,
                    Cidade = vm.Cidade,
                    Uf = vm.Uf,
                    Cep = vm.Cep
                }
            };

            // Contatos
            foreach (var e in vm.Emails.Where(x => !string.IsNullOrWhiteSpace(x.Email)))
                c.Emails.Add(new ClienteEmail { Id = Guid.NewGuid(), Email = e.Email.Trim(), Nome = e.Nome, Funcao = e.Funcao });

            foreach (var t in vm.Telefones.Where(x => !string.IsNullOrWhiteSpace(x.Numero)))
                c.Telefones.Add(new ClienteTelefone { Id = Guid.NewGuid(), Numero = t.Numero.Trim(), Nome = t.Nome, Funcao = t.Funcao });

            _db.Set<Cliente>().Add(c);
            await _db.SaveChangesAsync();

            TempData["ok"] = "Cliente cadastrado.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Financeiro/Clientes/Edit/{id}
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var c = await _db.Set<Cliente>()
                .Include(x => x.Emails)
                .Include(x => x.Telefones)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (c == null) return NotFound();

            var vm = new ClienteCreateVm
            {
                DocumentoTipo = c.DocumentoTipo,
                Documento = c.Documento,
                NomeRazao = c.NomeRazao,
                QuantidadeClientes = c.QuantidadeClientes,
                QuantidadeFuncionarios = c.QuantidadeFuncionarios,
                Logradouro = c.Endereco?.Logradouro ?? "",
                Numero = c.Endereco?.Numero ?? "",
                Complemento = c.Endereco?.Complemento ?? "",
                Bairro = c.Endereco?.Bairro ?? "",
                Cidade = c.Endereco?.Cidade ?? "",
                Uf = c.Endereco?.Uf ?? "",
                Cep = c.Endereco?.Cep ?? "",
                Emails = c.Emails.Select(e => new ClienteCreateVm.EmailItem { Email = e.Email, Nome = e.Nome, Funcao = e.Funcao }).ToList(),
                Telefones = c.Telefones.Select(t => new ClienteCreateVm.TelefoneItem { Numero = t.Numero, Nome = t.Nome, Funcao = t.Funcao }).ToList()
            };
            ViewBag.Id = id;
            return View(vm);
        }

        // POST: /Financeiro/Clientes/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ClienteCreateVm vm)
        {
            if (!ModelState.IsValid) { ViewBag.Id = id; return View(vm); }

            var c = await _db.Set<Cliente>()
                .Include(x => x.Emails)
                .Include(x => x.Telefones)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (c == null) return NotFound();

            c.DocumentoTipo = vm.DocumentoTipo;
            c.Documento = vm.Documento;
            c.NomeRazao = vm.NomeRazao;
            c.QuantidadeClientes = vm.QuantidadeClientes;
            c.QuantidadeFuncionarios = vm.QuantidadeFuncionarios;
            c.Endereco = new Endereco
            {
                Logradouro = vm.Logradouro,
                Numero = vm.Numero,
                Complemento = vm.Complemento,
                Bairro = vm.Bairro,
                Cidade = vm.Cidade,
                Uf = vm.Uf,
                Cep = vm.Cep
            };

            // Regrava contatos (estratégia simples: apaga e recria)
            _db.Set<ClienteEmail>().RemoveRange(c.Emails);
            _db.Set<ClienteTelefone>().RemoveRange(c.Telefones);

            foreach (var e in vm.Emails.Where(x => !string.IsNullOrWhiteSpace(x.Email)))
                c.Emails.Add(new ClienteEmail { Id = Guid.NewGuid(), Email = e.Email.Trim(), Nome = e.Nome, Funcao = e.Funcao });

            foreach (var t in vm.Telefones.Where(x => !string.IsNullOrWhiteSpace(x.Numero)))
                c.Telefones.Add(new ClienteTelefone { Id = Guid.NewGuid(), Numero = t.Numero.Trim(), Nome = t.Nome, Funcao = t.Funcao });

            await _db.SaveChangesAsync();
            TempData["ok"] = "Cliente atualizado.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Financeiro/Clientes/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var c = await _db.Set<Cliente>().FindAsync(id);
            if (c == null) return NotFound();

            _db.Set<Cliente>().Remove(c);
            await _db.SaveChangesAsync();

            TempData["ok"] = "Cliente removido.";
            return RedirectToAction(nameof(Index));
        }
    }
}
