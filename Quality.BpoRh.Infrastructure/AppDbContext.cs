using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain;

namespace Quality.BpoRh.Infrastructure;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Vacancy> Vacancies => Set<Vacancy>();
    public DbSet<Candidate> Candidates => Set<Candidate>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Tenant>().ToTable("tenants");
        builder.Entity<Employee>().ToTable("employees");
        builder.Entity<Vacancy>().ToTable("vacancies");
        builder.Entity<Candidate>().ToTable("candidates");

        builder.Entity<Vacancy>().Property(p => p.Title).HasMaxLength(180).IsRequired();
        builder.Entity<Vacancy>().Property(p => p.Status).HasMaxLength(32).HasDefaultValue("Open");
    }
}
