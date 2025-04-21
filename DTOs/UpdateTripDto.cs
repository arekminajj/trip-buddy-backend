using tripbuddy.Models;

namespace tripbuddy.DTOs;

public class UpdateTripDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? Price { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? ImageUrl { get; set; }
    public int? MaxMembers { get; set; }
    public string? StartLocation { get; set; }
    public string? EndLocation { get; set; }
}
