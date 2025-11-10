namespace Application.Menus.DTOs;

public class MenuGetDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; } 
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}