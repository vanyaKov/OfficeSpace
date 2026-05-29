using OfficeSpace.Domain.Enums;

namespace OfficeSpace.Application.DTOs;

public record ResourceDto(
    Guid Id,
    string Name,
    string? Description,
    ResourceType Type,
    bool IsActive,
    Guid OfficeId,
    string OfficeName);

public record CreateResourceRequest(
    string Name,
    string? Description,
    ResourceType Type,
    Guid OfficeId,
    bool IsActive = true);

public record UpdateResourceRequest(
    string Name,
    string? Description,
    ResourceType Type,
    Guid OfficeId,
    bool IsActive);
