using tripbuddy.Models;
using tripbuddy.DTOs;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;

using tripbuddy.Services;

namespace tripbuddy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TripController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ITripService _tripService;

        public TripController(
            ApplicationDbContext context,
            UserManager<User> userManager,
            ITripService tripService)
        {
            _context = context;
            _userManager = userManager;
            _tripService = tripService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponseTripDto>>> GetTrips()
        {
            var trips = await _tripService.GetAllTripsAsync();
            return Ok(trips);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseTripDto>> GetTrip(int id)
        {
            var trip = await _tripService.GetTripByIdAsync(id);

            if (trip == null) return NotFound();
            return Ok(trip);
        }

        [HttpPost]
        public async Task<ActionResult<Trip>> CreateTrip(CreateTripDto createdTrip)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var created = await _tripService.CreateTripAsync(createdTrip, user);
            if (!created)
                return BadRequest("Could not create trip.");

            return NoContent();
        }

        [HttpPost("{id}/join")]
        public async Task<IActionResult> JoinTrip(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var result = await _tripService.JoinTripAsync(id, user);

            return result switch
            {
                JoinTripResult.Success => Ok("Successfully joined the trip."),
                JoinTripResult.TripNotFound => NotFound("Trip not found."),
                JoinTripResult.AlreadyOwner => BadRequest("Owner is already part of the trip."),
                JoinTripResult.AlreadyMember => BadRequest("You are already a member of this trip."),
                JoinTripResult.TripFull => BadRequest("Trip is already full."),
                _ => StatusCode(500, "Unexpected error occurred.")
            };
        }

        [HttpPost("{id}/leave")]
        public async Task<IActionResult> LeaveTrip(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var result = await _tripService.LeaveTripAsync(id, user);

            return result switch
            {
                LeaveTripResult.Success => Ok("Successfully left the trip"),
                LeaveTripResult.TripNotFound => NotFound("Trip not found"),
                LeaveTripResult.UserIsTripOwner => BadRequest("User cannot leave a trip, they are owner of"),
                LeaveTripResult.NotPartOfTrip => BadRequest("User is not part of this trip"),
                _ => StatusCode(500, "Unexpected error occurred.")
            };
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrip(int id, UpdateTripDto updatedTrip)
        {
            var trip = await _tripService.UpdateTripAsync(id, updatedTrip);
            if (!trip) return NotFound();

            return Ok(trip);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var result = await _tripService.DeleteTripAsync(id, user);

            return result switch
            {
                DeleteTripResult.Success => Ok("Successfully deleted the trip"),
                DeleteTripResult.TripNotFound => NotFound("Trip not found"),
                DeleteTripResult.UserNotTripOwner => BadRequest("User is not the owner of the trip"),
                _ => StatusCode(500, "Unexpected error occurred.")
            };
        }

        [HttpGet("mine")]
        public async Task<ActionResult<IEnumerable<ResponseTripDto>>> GetMyTrips()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var trips = await _tripService.GetMyTripsAsync(user);
            return Ok(trips);
        }
    }
}
