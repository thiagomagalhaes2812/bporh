using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quality.BpoRh.Application;
using Quality.BpoRh.Domain;
namespace Quality.BpoRh.Web.Controllers;
[Authorize]
public class VacanciesController : Controller
{
    private readonly IVacancyService _service;
    public VacanciesController(IVacancyService service) => _service = service;
    private Guid CurrentTenantId => Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"); // Tenant demo
    public async Task<IActionResult> Index() => View(await _service.GetAllAsync(CurrentTenantId));
    public IActionResult Create() => View(new Vacancy());
    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Vacancy model)
    {
        if (!ModelState.IsValid) return View(model);
        model.TenantId = CurrentTenantId;
        await _service.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(Guid id)
    {
        var v = await _service.GetByIdAsync(id, CurrentTenantId);
        if (v is null) return NotFound();
        return View(v);
    }
    [HttpPost][ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Vacancy model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        model.TenantId = CurrentTenantId;
        await _service.UpdateAsync(model);
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(Guid id)
    {
        var v = await _service.GetByIdAsync(id, CurrentTenantId);
        if (v is null) return NotFound();
        return View(v);
    }
    [HttpPost, ActionName("Delete")][ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        await _service.DeleteAsync(id, CurrentTenantId);
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Kanban() => View(await _service.GetAllAsync(CurrentTenantId));
}
