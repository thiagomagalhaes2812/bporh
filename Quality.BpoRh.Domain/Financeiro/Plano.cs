using System.ComponentModel.DataAnnotations;

namespace Quality.BpoRh.Domain.Financeiro
{
    public class Plano
    {
        public Guid Id { get; set; }

        [Required, StringLength(120)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Descricao { get; set; }

        public bool Ativo { get; set; } = true;

        public ICollection<PlanoItem> Itens { get; set; } = new List<PlanoItem>();
        public ICollection<PlanoPrecoFaixa> Faixas { get; set; } = new List<PlanoPrecoFaixa>();
    }

    public class PlanoItem
    {
        public Guid Id { get; set; }
        public Guid PlanoId { get; set; }

        [Required, StringLength(160)]
        public string Nome { get; set; } = string.Empty; // Ex.: "Treinamento", "Agenda de Liderança", "Comunicação", "Gestão de Clima", "Onboard"

        public string? Observacao { get; set; }

        public Plano Plano { get; set; } = null!;
    }

    public class PlanoPrecoFaixa
    {
        public Guid Id { get; set; }
        public Guid PlanoId { get; set; }

        // Faixa por quantidade de funcionários
        public int MinFuncionarios { get; set; }
        public int? MaxFuncionarios { get; set; } // null = sem teto

        [Range(0, double.MaxValue)]
        public decimal ValorMensal { get; set; }

        public Plano Plano { get; set; } = null!;
    }

    public class PlanoAdicional
    {
        public Guid Id { get; set; }

        [Required, StringLength(140)]
        public string Nome { get; set; } = string.Empty; // Ex.: Sobre-demanda, Recrutamento e Seleção, Onboard, Gestão de Desempenho

        [StringLength(300)]
        public string? Descricao { get; set; }

        // Preço fixo ou por funcionário
        public bool PrecoPorFuncionario { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ValorBase { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
