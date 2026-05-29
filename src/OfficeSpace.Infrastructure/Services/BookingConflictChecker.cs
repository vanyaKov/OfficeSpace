using Microsoft.EntityFrameworkCore;
using OfficeSpace.Application.Common.Interfaces;
using OfficeSpace.Infrastructure.Persistence;

namespace OfficeSpace.Infrastructure.Services;

public class BookingConflictChecker : IBookingConflictChecker
{
    private readonly AppDbContext _db;

    public BookingConflictChecker(AppDbContext db) => _db = db;

    public Task<bool> HasConflictAsync(
        Guid resourceId,
        DateTime startUtc,
        DateTime endUtc,
        Guid? excludeBookingId = null,
        CancellationToken cancellationToken = default) =>
        _db.Bookings.AnyAsync(b =>
            b.ResourceId == resourceId
            && b.CancelledAt == null
            && b.Id != excludeBookingId
            && b.StartUtc < endUtc
            && b.EndUtc > startUtc,
            cancellationToken);
}
