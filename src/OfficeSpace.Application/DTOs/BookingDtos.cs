namespace OfficeSpace.Application.DTOs;

public record BookingDto(
    Guid Id,
    Guid UserId,
    string UserFullName,
    Guid ResourceId,
    string ResourceName,
    string ResourceType,
    DateTime StartUtc,
    DateTime EndUtc,
    string? Notes,
    bool IsCancelled);

public record CreateBookingRequest(
    Guid ResourceId,
    DateTime StartUtc,
    DateTime EndUtc,
    string? Notes);
