using JobHubCQRS.Common.Domains;

namespace JobHubCQRS.Entities;

public class Skill : EntityAuditBase<long>
{
    public string Name { get; set; } = string.Empty;

    // Navigation Properties (Many-to-Many)
    public virtual ICollection<Job> Jobs { get; set; } = [];
    public virtual ICollection<Subscriber> Subscribers { get; set; } = [];
}
