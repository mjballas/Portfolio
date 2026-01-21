namespace Portfolio.Api.Models;

public class Project
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Tech { get; set; } = "";
}