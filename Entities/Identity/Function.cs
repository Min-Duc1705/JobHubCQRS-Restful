namespace JobHubCQRS.Entities.Identity;

public class Function
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string ParrentId { get; set; } = string.Empty;
    public int? SortOrder { get; set; }
    public string CssClass { get; set; } = string.Empty;
    public bool? IsActive { get; set; }

    public virtual ICollection<Permission> Permissions { get; set; } = [];
    public virtual ICollection<ActionInFunction> ActionInFunctions { get; set; } = [];
}
