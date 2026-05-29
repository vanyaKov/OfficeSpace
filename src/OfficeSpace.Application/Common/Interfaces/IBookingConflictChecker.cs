namespace OfficeSpace.Application.Common.Interfaces;

public interface IBookingConflictChecker
{
    Task<bool> HasConflictAsync(
        Guid resourceId,
        DateTime startUtc,
        DateTime endUtc,
        Guid? excludeBookingId = null,
        CancellationToken cancellationToken = default);
}
