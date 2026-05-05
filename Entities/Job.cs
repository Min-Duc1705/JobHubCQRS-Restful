using JobHubCQRS.Common.Domains;
using JobHubCQRS.Enums;

namespace JobHubCQRS.Entities;

public class Job : EntityAuditBase<long>
{
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public double Salary { get; set; }
    public int Quantity { get; set; }
    public LevelEnum? Level { get; set; }
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Foreign Key
    public long? CompanyId { get; set; }

    // Navigation Properties
    public virtual Company? Company { get; set; }
    public virtual ICollection<Skill> Skills { get; set; } = [];
    public virtual ICollection<Resume> Resumes { get; set; } = [];
}
