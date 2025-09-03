using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain.Financeiro;
using Quality.BpoRh.Infrastructure.Persistence; // DbContext correto

namespace Quality.BpoRh.Infrastructure.Services.Financeiro
{
    public class AcompanhamentoService
    {
        private readonly AppDbContext _ctx;

        public AcompanhamentoService(AppDbContext db) // usa Persistence.AppDbContext
        {
            _ctx = db;
        }

        public async Task<decimal> CalcularValorPlanoAsync(ClientePlano contrato, int qtdFuncionarios)
        {
            var plano = await _ctx.Set<Plano>()
                                  .Include(p => p.Faixas)
                                  .FirstAsync(p => p.Id == contrato.PlanoId);

            var faixa = plano.Faixas
                .OrderBy(f => f.MinFuncionarios)
                .FirstOrDefault(f =>
                    qtdFuncionarios >= f.MinFuncionarios &&
                    (f.MaxFuncionarios == null || qtdFuncionarios <= f.MaxFuncionarios));

            if (faixa == null)
                throw new InvalidOperationException("Nenhuma faixa de preço encontrada para a quantidade de funcionários.");

            contrato.FaixaAplicadaId = faixa.Id;
            contrato.ValorBaseMensal = faixa.ValorMensal;

            await _ctx.Entry(contrato).Collection(c => c.Adicionais).LoadAsync();

            decimal totalAdicionais = 0m;
            if (contrato.Adicionais.Any())
            {
                var ids = contrato.Adicionais.Select(a => a.PlanoAdicionalId).ToList();
                var defs = await _ctx.Set<PlanoAdicional>().Where(x => ids.Contains(x.Id)).ToListAsync();

                foreach (var ad in contrato.Adicionais)
                {
                    var def = defs.First(d => d.Id == ad.PlanoAdicionalId);
                    var qty = ad.Quantidade ?? 1;
                    var unit = def.PrecoPorFuncionario ? def.ValorBase * qtdFuncionarios : def.ValorBase;
                    ad.ValorUnitarioAplicado = unit;
                    totalAdicionais += unit * qty;
                }
            }

            return faixa.ValorMensal + totalAdicionais;
        }

        public async Task<int> GerarCompetenciaAsync(int ano, int mes)
        {
            var inicio = new DateTime(ano, mes, 1);
            var fim = inicio.AddMonths(1).AddDays(-1);

            var ativos = await _ctx.Set<ClientePlano>()
                .Include(cp => cp.Cliente)
                .Include(cp => cp.Adicionais)
                .Where(cp => cp.Status == StatusContrato.Ativo
                          && cp.InicioVigencia <= fim
                          && (cp.FimVigencia == null || cp.FimVigencia >= inicio))
                .ToListAsync();

            int criados = 0;

            foreach (var cp in ativos)
            {
                bool existe = await _ctx.Set<LancamentoMensal>()
                    .AnyAsync(l => l.ClientePlanoId == cp.Id && l.Ano == ano && l.Mes == mes);

                if (existe) continue;

                var valor = await CalcularValorPlanoAsync(cp, cp.Cliente.QuantidadeFuncionarios);

                await _ctx.Set<LancamentoMensal>().AddAsync(new LancamentoMensal
                {
                    Id = Guid.NewGuid(),
                    ClientePlanoId = cp.Id,
                    Ano = ano,
                    Mes = mes,
                    ValorPrevisto = valor,
                    Status = StatusLancamento.Aguardando
                });

                criados++;
            }

            await _ctx.SaveChangesAsync();
            return criados;
        }
    }
}
