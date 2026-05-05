using JobHubCQRS.Common.Domains;
using JobHubCQRS.Entities.Identity;
using JobHubCQRS.Enums;

namespace JobHubCQRS.Entities;

public class Resume : EntityAuditBase<long>
{
    public string Email { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public ResumeStateEnum Status { get; set; } = ResumeStateEnum.Pending;

    // Foreign Keys
    public Guid? UserId { get; set; }
    public long? JobId { get; set; }

    // Navigation Properties
    public virtual AppUser? User { get; set; }
    public virtual Job? Job { get; set; }
}
