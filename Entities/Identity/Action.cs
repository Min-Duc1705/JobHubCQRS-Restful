namespace JobHubCQRS.Entities.Identity;

public class Action
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? SortOrder { get; set; }
    public bool? IsActive { get; set; }

    public virtual ICollection<Permission> Permissions { get; set; } = [];
    public virtual ICollection<ActionInFunction> ActionInFunctions { get; set; } = [];
}
