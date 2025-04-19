namespace tripbuddy.Models;

public class Location 
{
    public int Id { get; set; }
    public float Longitude { get; set; }
    public float Latitude { get; set; }
    public required string Name { get; set; }
}
