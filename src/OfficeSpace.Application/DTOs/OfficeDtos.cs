namespace OfficeSpace.Application.DTOs;

public record OfficeDto(Guid Id, string Name, string Address, int Floor);

public record CreateOfficeRequest(string Name, string Address, int Floor);

public record UpdateOfficeRequest(string Name, string Address, int Floor);
