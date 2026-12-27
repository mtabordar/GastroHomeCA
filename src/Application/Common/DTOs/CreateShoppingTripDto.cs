namespace GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Data transfer object for creating a new shopping trip.
/// </summary>
public class CreateShoppingTripDto
{
    public DateTime TripDate { get; init; }
    public string? Note { get; init; }
    public int? StoreId { get; init; }
}