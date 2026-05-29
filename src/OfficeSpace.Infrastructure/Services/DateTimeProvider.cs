using OfficeSpace.Application.Common.Interfaces;

namespace OfficeSpace.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
