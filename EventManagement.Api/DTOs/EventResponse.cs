namespace EventManagement.Api.DTOs;

public sealed record EventResponse(
    int Id,
    string Title,
    string? Description,
    DateTime StartAt,
    DateTime EndAt);