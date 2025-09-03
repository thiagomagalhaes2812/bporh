using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Quality.BpoRh.Domain.Financeiro;

namespace Quality.BpoRh.Web.Areas.Financeiro.Models
{
    // VM de Cliente (cadastro/edição) — inclui e-mails e telefones
    public class ClienteCreateVm
    {
        [Required] public DocumentoTipo DocumentoTipo { get; set; }

        [Required, StringLength(18)]
        public string Documento { get; set; } = string.Empty;

        [Required, StringLength(160)]
        public string NomeRazao { get; set; } = string.Empty;

        // Endereço
        public string Logradouro { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;

        public int? QuantidadeClientes { get; set; }

        [Range(1, int.MaxValue)]
        public int QuantidadeFuncionarios { get; set; }

        // Contatos
        public List<EmailItem> Emails { get; set; } = new();
        public List<TelefoneItem> Telefones { get; set; } = new();

        public class EmailItem
        {
            [Required, EmailAddress, StringLength(160)]
            public string Email { get; set; } = string.Empty;

            [StringLength(80)]
            public string? Nome { get; set; }

            [StringLength(60)]
            public string? Funcao { get; set; }
        }

        public class TelefoneItem
        {
            [Required, StringLength(20)]
            public string Numero { get; set; } = string.Empty;

            [Required, StringLength(80)]
            public string Nome { get; set; } = string.Empty;

            [StringLength(60)]
            public string? Funcao { get; set; }
        }
    }

    // VM para associar Plano ao Cliente (tela Novo do ClientePlanosController)
    public class ClientePlanoCreateVm
    {
        [Required] public Guid ClienteId { get; set; }
        [Required] public Guid PlanoId { get; set; }
        public DateTime InicioVigencia { get; set; } = DateTime.Today;

        // Adicionais selecionados (lista dinâmica)
        public List<AdicionalSelect> Adicionais { get; set; } = new();

        public class AdicionalSelect
        {
            public Guid PlanoAdicionalId { get; set; }
            public int? Quantidade { get; set; }
        }
    }
}
