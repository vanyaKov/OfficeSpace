using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Domain.Entities;

public class Resource
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ResourceType Type { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid OfficeId { get; set; }
    public Office Office { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
