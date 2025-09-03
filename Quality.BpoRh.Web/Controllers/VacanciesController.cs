using Microsoft.AspNetCore.Mvc;
using Quality.BpoRh.Domain;
using Quality.BpoRh.Application; // IVacancyService
using Microsoft.AspNetCore.Authorization;
using Quality.BpoRh.Infrastructure.Identity;

namespace Quality.BpoRh.Web.Controllers;

[ApiController]
[Route("api/v1/tenants/{tenantId:guid}/vacancies")]
public class VacanciesController : ControllerBase
{
    private readonly IVacancyService _service;

    public VacanciesController(IVacancyService service)
    {
        _service = service;
    }

    /// <summary>Lista todas as vagas do tenant</summary>
    [HttpGet]
    public async Task<ActionResult<List<Vacancy>>> GetAll(Guid tenantId)
    {
        var list = await _service.GetAllAsync(tenantId);
        return Ok(list);
    }

    /// <summary>Obtém uma vaga específica</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Vacancy>> GetById(Guid tenantId, Guid id)
    {
        var item = await _service.GetByIdAsync(id, tenantId);
        return item is null ? NotFound() : Ok(item);
    }

    /// <summary>Cria uma nova vaga</summary>
    [HttpPost]
    public async Task<ActionResult<Vacancy>> Create(Guid tenantId, [FromBody] Vacancy vacancy)
    {
        // Mantém o seu modelo/serviço como está, sem DTO por enquanto.
        vacancy.TenantId = tenantId; // garante o tenant do path
        var created = await _service.CreateAsync(vacancy);
        return CreatedAtAction(nameof(GetById), new { tenantId, id = created.Id }, created);
    }

    /// <summary>Atualiza uma vaga</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid tenantId, Guid id, [FromBody] Vacancy vacancy)
    {
        if (vacancy.Id != id) return BadRequest("Id do corpo difere do Id da rota.");
        vacancy.TenantId = tenantId; // garante o tenant do path
        await _service.UpdateAsync(vacancy);
        return NoContent();
    }

    /// <summary>Remove uma vaga</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid tenantId, Guid id)
    {
        await _service.DeleteAsync(id, tenantId);
        return NoContent();
    }
}
