namespace CargoHub.Api.Models;
public class Permission : IEntity
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
    public string Resource { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
}