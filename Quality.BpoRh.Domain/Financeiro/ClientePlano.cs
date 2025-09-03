using System.ComponentModel.DataAnnotations;

namespace Quality.BpoRh.Domain.Financeiro
{
    public enum StatusContrato { Rascunho = 0, Ativo = 1, Suspenso = 2, Encerrado = 3 }

    public class ClientePlano
    {
        public Guid Id { get; set; }

        [Required]
        public Guid ClienteId { get; set; }

        [Required]
        public Guid PlanoId { get; set; }

        public DateTime InicioVigencia { get; set; } = DateTime.UtcNow.Date;
        public DateTime? FimVigencia { get; set; }

        public StatusContrato Status { get; set; } = StatusContrato.Ativo;

        // snapshot da faixa aplicada no momento da contratação
        public Guid? FaixaAplicadaId { get; set; }
        public decimal ValorBaseMensal { get; set; } // do plano (sem adicionais) para a faixa atual

        public Cliente Cliente { get; set; } = null!;
        public Plano Plano { get; set; } = null!;
        public PlanoPrecoFaixa? FaixaAplicada { get; set; }

        public ICollection<ClientePlanoAdicional> Adicionais { get; set; } = new List<ClientePlanoAdicional>();
    }

    public class ClientePlanoAdicional
    {
        public Guid Id { get; set; }

        public Guid ClientePlanoId { get; set; }
        public Guid PlanoAdicionalId { get; set; }

        // quantidade opcional (para serviços que podem ser múltiplos/mensais)
        public int? Quantidade { get; set; }

        // snapshot de preço aplicado no momento da inclusão
        public decimal ValorUnitarioAplicado { get; set; }

        public ClientePlano ClientePlano { get; set; } = null!;
        public PlanoAdicional PlanoAdicional { get; set; } = null!;
    }
}
