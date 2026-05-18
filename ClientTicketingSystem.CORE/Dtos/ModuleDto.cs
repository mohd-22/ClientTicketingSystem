namespace ClientTicketingSystem.Core.Dtos;
public class ModuleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid ProdutId { get; set; }
}
