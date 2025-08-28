namespace Quality.BpoRh.Domain;
public enum VacancyStage { Sourcing = 0, Screening = 1, Interview = 2, Offer = 3, Hired = 4, Rejected = 5 }
public class Vacancy
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Open";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
