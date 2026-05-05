using JobHubCQRS.Common.Domains;

namespace JobHubCQRS.Entities;

public class Subscriber : EntityAuditBase<long>
{
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    // Navigation Properties (Many-to-Many với Skill)
    public virtual ICollection<Skill> Skills { get; set; } = [];
}
