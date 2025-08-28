namespace Quality.BpoRh.Domain;
public class Candidate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid VacancyId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public VacancyStage Stage { get; set; } = VacancyStage.Sourcing;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
