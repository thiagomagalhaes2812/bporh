using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Quality.BpoRh.Domain.Financeiro.Validations;

namespace Quality.BpoRh.Domain.Financeiro
{
    public class Cliente
    {
        public Guid Id { get; set; }

        [Required]
        public DocumentoTipo DocumentoTipo { get; set; }

        [Required, StringLength(18)]
        [CpfCnpj]
        public string Documento { get; set; } = string.Empty;

        [Required, StringLength(160)]
        public string NomeRazao { get; set; } = string.Empty;

        // Endereço como Owned Type (configurado no AppDbContext)
        public Endereco Endereco { get; set; } = new();

        public int? QuantidadeClientes { get; set; } // opcional

        [Range(1, int.MaxValue, ErrorMessage = "Quantidade de funcionários é obrigatória e deve ser maior que zero.")]
        public int QuantidadeFuncionarios { get; set; }

        // Contatos
        public ICollection<ClienteEmail> Emails { get; set; } = new List<ClienteEmail>();
        public ICollection<ClienteTelefone> Telefones { get; set; } = new List<ClienteTelefone>();

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Contratos (associações com Plano)
        public ICollection<ClientePlano> Contratos { get; set; } = new List<ClientePlano>();
    }

    public class ClienteEmail
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }

        [Required, EmailAddress, StringLength(160)]
        public string Email { get; set; } = string.Empty;

        [StringLength(80)]
        public string? Nome { get; set; } // nome do contato (opcional)

        [StringLength(60)]
        public string? Funcao { get; set; } // função do contato (opcional)

        public Cliente Cliente { get; set; } = null!;
    }

    public class ClienteTelefone
    {
        public Guid Id { get; set; }
        public Guid ClienteId { get; set; }

        [Required, StringLength(20)]
        public string Numero { get; set; } = string.Empty; // máscara no front

        [Required, StringLength(80)]
        public string Nome { get; set; } = string.Empty; // nome do responsável

        [StringLength(60)]
        public string? Funcao { get; set; } // ex.: Financeiro, RH, TI

        public Cliente Cliente { get; set; } = null!;
    }
}
