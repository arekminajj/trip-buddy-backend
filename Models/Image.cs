namespace tripbuddy.Models;

public class Image
{
    public int Id { get; set; }
    public required string ImageUrl { get; set; }
    public string? Description { get; set; }
}
