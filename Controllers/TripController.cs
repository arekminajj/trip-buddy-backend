using tripbuddy.Models;
using tripbuddy.DTOs;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace tripbuddy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;

        public TripController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponseTripDto>>> GetTrips()
        {
            return await _context.Trips
               .Include(t => t.Owner)
               .Include(t => t.Members)
               .Select(t => new ResponseTripDto
               {
                   Id = t.Id,
                   Name = t.Name,
                   Description = t.Description,
                   Price = t.Price,
                   StartDate = t.StartDate,
                   EndDate = t.EndDate,
                   MaxMembers = t.MaxMembers,
                   ImageUrl = t.ImageUrl,
                   StartLocation = t.StartLocation,
                   EndLocation = t.EndLocation,
                   Owner = new UserDto
                   {
                       Id = t.Owner.Id,
                       UserName = t.Owner.UserName,
                       Email = t.Owner.Email,
                       ProfilePictureURI = t.Owner.ProfilePictureURI
                   },
                   Members = t.Members.Select(m => new UserDto
                   {
                       Id = m.Id,
                       UserName = m.UserName,
                       Email = m.Email,
                       ProfilePictureURI = m.ProfilePictureURI
                   }).ToList()
               })
               .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseTripDto>> GetTrip(int id)
        {
            var trip = await _context.Trips
                .Include(t => t.Owner)
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null) return NotFound();

            return new ResponseTripDto
            {
                Id = trip.Id,
                Name = trip.Name,
                Description = trip.Description,
                Price = trip.Price,
                StartDate = trip.StartDate,
                EndDate = trip.EndDate,
                MaxMembers = trip.MaxMembers,
                ImageUrl = trip.ImageUrl,
                StartLocation = trip.StartLocation,
                EndLocation = trip.EndLocation,
                Owner = trip.Owner == null ? null : new UserDto
                {
                    Id = trip.Owner.Id,
                    UserName = trip.Owner.UserName,
                    Email = trip.Owner.Email,
                    ProfilePictureURI = trip.Owner.ProfilePictureURI
                },
                Members = trip.Members.Select(m => new UserDto
                {
                    Id = m.Id,
                    UserName = m.UserName,
                    Email = m.Email,
                    ProfilePictureURI = m.ProfilePictureURI
                }).ToList()
            };

        }

        [HttpPost]
        public async Task<ActionResult<Trip>> CreateTrip(CreateTripDto createdTrip)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var trip = new Trip
            {
                Name = createdTrip.Name,
                Description = createdTrip.Description,
                Price = createdTrip.Price,
                StartDate = createdTrip.StartDate.ToUniversalTime(),
                EndDate = createdTrip.EndDate.ToUniversalTime(),
                MaxMembers = createdTrip.MaxMembers,
                StartLocation = createdTrip.StartLocation,
                EndLocation = createdTrip.EndLocation,
                ImageUrl = createdTrip.ImageUrl,
                Owner = user,
                OwnerId = user.Id
            };

            _context.Trips.Add(trip);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{id}/join")]
        public async Task<IActionResult> JoinTrip(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var trip = await _context.Trips
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (trip == null) return NotFound();

            if (trip.OwnerId == user.Id)
                return BadRequest("Owner is already part of the trip.");

            if (trip.Members.Any(m => m.Id == user.Id))
                return BadRequest("You are already a member of this trip.");

            if (trip.Members.Count >= trip.MaxMembers)
                return BadRequest("Trip is already full.");

            trip.Members.Add(user);
            await _context.SaveChangesAsync();

            return Ok("Successfully joined the trip.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrip(int id, UpdateTripDto updatedTrip)
        {
            var trip = await _context.Trips.FindAsync(id);
            if (trip == null) return NotFound();

            if (updatedTrip.Name != null)
                trip.Name = updatedTrip.Name;

            if (updatedTrip.Description != null)
                trip.Description = updatedTrip.Description;

            if (updatedTrip.ImageUrl != null)
                trip.ImageUrl = updatedTrip.ImageUrl;

            if (updatedTrip.Price != null)
                trip.Price = updatedTrip.Price.Value;

            if (updatedTrip.StartDate != null)
                trip.StartDate = updatedTrip.StartDate.Value;

            if (updatedTrip.EndDate != null)
                trip.EndDate = updatedTrip.EndDate.Value;

            if (updatedTrip.MaxMembers != null)
                trip.MaxMembers = updatedTrip.MaxMembers.Value;

            if (updatedTrip.StartLocation != null)
                trip.StartLocation = updatedTrip.StartLocation;

            if (updatedTrip.EndLocation != null)
                trip.EndLocation = updatedTrip.EndLocation;

            await _context.SaveChangesAsync();
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            //TODO: ALLOW ONLY TRIP OWNER TO DELETE.
            var trip = await _context.Trips.FindAsync(id);
            if (trip == null) return NotFound();

            _context.Trips.Remove(trip);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
        [HttpGet("mine")]
        public async Task<ActionResult<IEnumerable<ResponseTripDto>>> GetMyTrips()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var trips = await _context.Trips
                .Include(t => t.Owner)
                .Include(t => t.Members)
                .Where(t => t.OwnerId == user.Id || t.Members.Any(m => m.Id == user.Id))
                .Select(t => new ResponseTripDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    Price = t.Price,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate,
                    MaxMembers = t.MaxMembers,
                    ImageUrl = t.ImageUrl,
                    StartLocation = t.StartLocation,
                    EndLocation = t.EndLocation,
                    Owner = t.Owner == null ? null : new UserDto
                    {
                        Id = t.Owner.Id,
                        UserName = t.Owner.UserName,
                        Email = t.Owner.Email,
                        ProfilePictureURI = t.Owner.ProfilePictureURI
                    },
                    Members = t.Members.Select(m => new UserDto
                    {
                        Id = m.Id,
                        UserName = m.UserName,
                        Email = m.Email,
                        ProfilePictureURI = m.ProfilePictureURI
                    }).ToList()
                })
                .ToListAsync();

            return Ok(trips);
        }
    }
}
