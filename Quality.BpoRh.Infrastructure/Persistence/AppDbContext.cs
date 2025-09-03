using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain.Financeiro;

namespace Quality.BpoRh.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

        // ===== DbSets existentes do seu projeto =====
        // ... (mantenha aqui os DbSet que você já tinha antes)

        // ===== DbSets do Módulo Financeiro =====
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<ClienteEmail> ClienteEmails => Set<ClienteEmail>();
        public DbSet<ClienteTelefone> ClienteTelefones => Set<ClienteTelefone>();

        public DbSet<Plano> Planos => Set<Plano>();
        public DbSet<PlanoItem> PlanoItens => Set<PlanoItem>();
        public DbSet<PlanoPrecoFaixa> PlanoFaixas => Set<PlanoPrecoFaixa>();
        public DbSet<PlanoAdicional> PlanosAdicionais => Set<PlanoAdicional>();

        public DbSet<ClientePlano> ClientePlanos => Set<ClientePlano>();
        public DbSet<ClientePlanoAdicional> ClientePlanoAdicionais => Set<ClientePlanoAdicional>();

        public DbSet<LancamentoMensal> LancamentosMensais => Set<LancamentoMensal>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // ===== Cliente =====
            mb.Entity<Cliente>().OwnsOne(c => c.Endereco);

            mb.Entity<Cliente>()
              .HasIndex(c => c.Documento)
              .IsUnique();

            // Contatos do Cliente
            mb.Entity<ClienteEmail>()
              .HasOne(e => e.Cliente)
              .WithMany(c => c.Emails)
              .HasForeignKey(e => e.ClienteId)
              .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<ClienteTelefone>()
              .HasOne(t => t.Cliente)
              .WithMany(c => c.Telefones)
              .HasForeignKey(t => t.ClienteId)
              .OnDelete(DeleteBehavior.Cascade);

            // ===== Plano =====
            mb.Entity<Plano>()
              .HasMany(p => p.Itens)
              .WithOne(i => i.Plano)
              .HasForeignKey(i => i.PlanoId)
              .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<Plano>()
              .HasMany(p => p.Faixas)
              .WithOne(f => f.Plano)
              .HasForeignKey(f => f.PlanoId)
              .OnDelete(DeleteBehavior.Cascade);

            // ===== ClientePlano (Contrato) =====
            mb.Entity<ClientePlano>()
              .HasOne(cp => cp.Cliente)
              .WithMany(c => c.Contratos)
              .HasForeignKey(cp => cp.ClienteId);

            mb.Entity<ClientePlano>()
              .HasOne(cp => cp.Plano)
              .WithMany()
              .HasForeignKey(cp => cp.PlanoId);

            mb.Entity<ClientePlano>()
              .HasOne(cp => cp.FaixaAplicada)
              .WithMany()
              .HasForeignKey(cp => cp.FaixaAplicadaId)
              .OnDelete(DeleteBehavior.Restrict);

            // ===== Adicionais do contrato =====
            mb.Entity<ClientePlanoAdicional>()
              .HasOne(a => a.ClientePlano)
              .WithMany(cp => cp.Adicionais)
              .HasForeignKey(a => a.ClientePlanoId);

            mb.Entity<ClientePlanoAdicional>()
              .HasOne(a => a.PlanoAdicional)
              .WithMany()
              .HasForeignKey(a => a.PlanoAdicionalId);

            // ===== Lançamentos Mensais =====
            mb.Entity<LancamentoMensal>()
              .HasIndex(l => new { l.ClientePlanoId, l.Ano, l.Mes })
              .IsUnique();
        }
    }
}
