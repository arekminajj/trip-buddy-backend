using tripbuddy.Models;

namespace tripbuddy.DTOs;

public class CreateTripDto
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public int Price { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int MaxMembers { get; set; }
    public string? ImageUrl { get; set; }
    public required string StartLocation { get; set; }
    public required string EndLocation { get; set; }
}
