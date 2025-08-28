using Microsoft.EntityFrameworkCore;
using Quality.BpoRh.Domain;
using Quality.BpoRh.Infrastructure;
namespace Quality.BpoRh.Application;
public class VacancyService : IVacancyService
{
    private readonly AppDbContext _ctx;
    public VacancyService(AppDbContext ctx) => _ctx = ctx;
    public async Task<List<Vacancy>> GetAllAsync(Guid tenantId) =>
        await _ctx.Vacancies.Where(v => v.TenantId == tenantId).OrderByDescending(v => v.CreatedAt).ToListAsync();
    public async Task<Vacancy?> GetByIdAsync(Guid id, Guid tenantId) =>
        await _ctx.Vacancies.FirstOrDefaultAsync(v => v.Id == id && v.TenantId == tenantId);
    public async Task<Vacancy> CreateAsync(Vacancy vacancy)
    {
        _ctx.Vacancies.Add(vacancy);
        await _ctx.SaveChangesAsync();
        return vacancy;
    }
    public async Task UpdateAsync(Vacancy vacancy)
    {
        _ctx.Vacancies.Update(vacancy);
        await _ctx.SaveChangesAsync();
    }
    public async Task DeleteAsync(Guid id, Guid tenantId)
    {
        var entity = await GetByIdAsync(id, tenantId);
        if (entity is null) return;
        _ctx.Vacancies.Remove(entity);
        await _ctx.SaveChangesAsync();
    }
}
