using Microsoft.AspNetCore.Identity;

namespace JobHubCQRS.Entities.Identity;

public class AppRole : IdentityRole<Guid>
{
    public string Description { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;

    public virtual ICollection<IdentityUserRole<Guid>> UserRoles { get; set; } = [];
    public virtual ICollection<IdentityRoleClaim<Guid>> Claims { get; set; } = [];
    public virtual ICollection<Permission> Permissions { get; set; } = [];
}
