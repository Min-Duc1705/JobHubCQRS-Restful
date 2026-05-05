using JobHubCQRS.Common.Domains;
using JobHubCQRS.Entities.Identity;

namespace JobHubCQRS.Entities;

public class Company : EntityAuditBase<long>
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? Logo { get; set; }

    public virtual ICollection<AppUser> Users { get; set; } = [];
    public virtual ICollection<Job> Jobs { get; set; } = [];
}
