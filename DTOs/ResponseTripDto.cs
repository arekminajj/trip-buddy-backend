namespace tripbuddy.DTOs;

public class ResponseTripDto
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? Price { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? MaxMembers { get; set; }
    public string? ImageUrl { get; set; }
    public string? StartLocation { get; set; }
    public string? EndLocation { get; set; }
    
    public UserDto? Owner { get; set; }
    
    public List<UserDto>? Members { get; set; }
}
