using tripbuddy.DTOs;
using tripbuddy.Models;

using Microsoft.EntityFrameworkCore;

namespace tripbuddy.Services;

public class TripService : ITripService
{
    private readonly ApplicationDbContext _ctx;
    public TripService(ApplicationDbContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<IEnumerable<ResponseTripDto>> GetAllTripsAsync()
    {
        return await _ctx.Trips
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

    public async Task<ResponseTripDto?> GetTripByIdAsync(int id)
    {
        var trip = await _ctx.Trips
                .Include(t => t.Owner)
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.Id == id);

        if (trip == null) return null;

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

    public async Task<bool> CreateTripAsync(CreateTripDto createdTrip, User user)
    {
        try
        {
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

            _ctx.Trips.Add(trip);
            await _ctx.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public async Task<JoinTripResult> JoinTripAsync(int tripId, User user)
    {
        var trip = await _ctx.Trips
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.Id == tripId);

        if (trip == null) return JoinTripResult.TripNotFound;

        if (trip.OwnerId == user.Id)
            return JoinTripResult.AlreadyOwner;

        if (trip.Members.Any(m => m.Id == user.Id))
            return JoinTripResult.AlreadyMember;

        if (trip.Members.Count >= trip.MaxMembers)
            return JoinTripResult.TripFull;

        trip.Members.Add(user);
        await _ctx.SaveChangesAsync();

        return JoinTripResult.Success;
    }

    public async Task<LeaveTripResult> LeaveTripAsync(int tripId, User user)
    {
        var trip = await _ctx.Trips
                .Include(t => t.Members)
                .FirstOrDefaultAsync(t => t.Id == tripId);

        if (trip == null) return LeaveTripResult.TripNotFound;

        if (trip.OwnerId == user.Id)
            return LeaveTripResult.UserIsTripOwner;

        if (!trip.Members.Any(m => m.Id == user.Id))
            return LeaveTripResult.NotPartOfTrip;

        trip.Members.Remove(user);
        await _ctx.SaveChangesAsync();

        return LeaveTripResult.Success;
    }

    public async Task<bool> UpdateTripAsync(int id, UpdateTripDto updatedTrip)
    {
        var trip = await _ctx.Trips.FindAsync(id);
        if (trip == null) return false;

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

        await _ctx.SaveChangesAsync();
        return true;
    }

    public async Task<DeleteTripResult> DeleteTripAsync(int id, User user)
    {
        var trip = await _ctx.Trips.FindAsync(id);
        if (trip == null)
            return DeleteTripResult.TripNotFound;

        if (trip.Owner != user)
            return DeleteTripResult.UserNotTripOwner;
        
        _ctx.Trips.Remove(trip);
        await _ctx.SaveChangesAsync();

        return DeleteTripResult.Success;
    }

    public async Task<IEnumerable<ResponseTripDto>> GetMyTripsAsync(User user)
    {
        var trips = await _ctx.Trips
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

        return trips;
    }
}
