using System.ComponentModel.DataAnnotations;

namespace Quality.BpoRh.Domain.Financeiro
{
    public enum StatusLancamento { Aguardando = 0, Pago = 1, Isento = 2, Cancelado = 3 }

    public class LancamentoMensal
    {
        public Guid Id { get; set; }
        public Guid ClientePlanoId { get; set; }

        // Competência (ano-mês)
        [Range(2000, 2100)]
        public int Ano { get; set; }

        [Range(1, 12)]
        public int Mes { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ValorPrevisto { get; set; }

        public decimal? ValorPago { get; set; }
        public DateTime? DataPagamento { get; set; }

        [StringLength(300)]
        public string? Observacao { get; set; }

        public StatusLancamento Status { get; set; } = StatusLancamento.Aguardando;

        public ClientePlano ClientePlano { get; set; } = null!;
    }
}
