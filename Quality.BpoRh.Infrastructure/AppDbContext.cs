using System;
using System.Linq;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Quality.BpoRh.Domain;                       // Vacancy
using Quality.BpoRh.Infrastructure.Identity;      // AppUser, AppRole

namespace Quality.BpoRh.Infrastructure
{
    public sealed class AppDbContext : IdentityDbContext<AppUser, AppRole, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Seu agregado existente:
        public DbSet<Vacancy> Vacancies { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // importante p/ Identity

            // Aplica IEntityTypeConfiguration<> do assembly Infrastructure (se houver)
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Conversões auxiliares DateOnly/TimeOnly (seguras para provedores sem suporte nativo)
            var dateOnlyConverter = new ValueConverter<DateOnly, DateTime>(
                to => to.ToDateTime(TimeOnly.MinValue),
                from => DateOnly.FromDateTime(from));

            var nullableDateOnlyConverter = new ValueConverter<DateOnly?, DateTime?>(
                to => to.HasValue ? to.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                from => from.HasValue ? DateOnly.FromDateTime(from.Value) : (DateOnly?)null);

            var timeOnlyConverter = new ValueConverter<TimeOnly, TimeSpan>(
                to => to.ToTimeSpan(),
                from => TimeOnly.FromTimeSpan(from));

            var nullableTimeOnlyConverter = new ValueConverter<TimeOnly?, TimeSpan?>(
                to => to.HasValue ? to.Value.ToTimeSpan() : (TimeSpan?)null,
                from => from.HasValue ? TimeOnly.FromTimeSpan(from.Value) : (TimeOnly?)null);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var clr = entityType.ClrType;
                var entity = modelBuilder.Entity(clr);

                foreach (var p in clr.GetProperties().Where(p => p.PropertyType == typeof(DateOnly)))
                    entity.Property(p.Name).HasConversion(dateOnlyConverter);

                foreach (var p in clr.GetProperties().Where(p => p.PropertyType == typeof(DateOnly?)))
                    entity.Property(p.Name).HasConversion(nullableDateOnlyConverter);

                foreach (var p in clr.GetProperties().Where(p => p.PropertyType == typeof(TimeOnly)))
                    entity.Property(p.Name).HasConversion(timeOnlyConverter);

                foreach (var p in clr.GetProperties().Where(p => p.PropertyType == typeof(TimeOnly?)))
                    entity.Property(p.Name).HasConversion(nullableTimeOnlyConverter);
            }
        }
    }
}
