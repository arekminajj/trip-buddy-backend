using Microsoft.AspNetCore.Identity;

namespace tripbuddy.Models;

public class User : IdentityUser
{
    public string? Bio { get; set; }
    public string? ProfilePictureURI { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
