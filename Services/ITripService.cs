using tripbuddy.DTOs;
using tripbuddy.Models;

namespace tripbuddy.Services;

public interface ITripService
{
    Task<IEnumerable<ResponseTripDto>> GetAllTripsAsync();
    Task<ResponseTripDto?> GetTripByIdAsync(int id);
    Task<bool> CreateTripAsync(CreateTripDto createdTrip, User user);
    Task<JoinTripResult> JoinTripAsync(int tripId, User user);
    Task<LeaveTripResult> LeaveTripAsync(int tripId, User user);
    Task<bool> UpdateTripAsync(int id, UpdateTripDto updatedTrip);
    Task<DeleteTripResult> DeleteTripAsync(int id, User user);
    Task<IEnumerable<ResponseTripDto>> GetMyTripsAsync(User user);
}
