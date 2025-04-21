namespace tripbuddy.Models;

public class Trip
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int Price { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxMembers { get; set; }
    public required string StartLocation { get; set; }
    public required string EndLocation { get; set; }
    public string? ImageUrl { get; set; }
    public ICollection<User> Members { get; set; } = new List<User>();

    public string? OwnerId { get; set; }
    public required User Owner { get; set; }
}
