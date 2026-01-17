namespace Baithuchanh4.Domain.Entities;

public class Class
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Student> Students { get; set; } = new();
}
