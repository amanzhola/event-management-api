using EventManagement.Api.DTOs;
using EventManagement.Api.Exceptions;
using EventManagement.Api.Models;

namespace EventManagement.Api.Services;

public sealed class EventService : IEventService
{
    private readonly List<Event> _events = new();

    private readonly object _syncRoot = new();

    private int _nextId = 1;

    public IReadOnlyList<EventResponse> GetAll()
    {
        lock (_syncRoot)
        {
            return _events
                .Select(ToResponse)
                .ToList();
        }
    }

    public EventResponse? GetById(int id)
    {
        lock (_syncRoot)
        {
            var item = _events
                .FirstOrDefault(e => e.Id == id);

            return item is null
                ? null
                : ToResponse(item);
        }
    }

    public EventResponse Create(EventRequest request)
    {
        Validate(request);

        lock (_syncRoot)
        {
            var item = ToEvent(_nextId++, request);

            _events.Add(item);

            return ToResponse(item);
        }
    }

    public EventResponse? Update(
        int id,
        EventRequest request)
    {
        Validate(request);

        lock (_syncRoot)
        {
            int index = _events
                .FindIndex(e => e.Id == id);

            if (index == -1)
            {
                return null;
            }

            var updated = ToEvent(id, request);

            _events[index] = updated;

            return ToResponse(updated);
        }
    }

    public bool Delete(int id)
    {
        lock (_syncRoot)
        {
            int index = _events
                .FindIndex(e => e.Id == id);

            if (index == -1)
            {
                return false;
            }

            _events.RemoveAt(index);

            return true;
        }
    }

    private static void Validate(EventRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new EventValidationException(
                "Title is required.");
        }

        if (!request.StartAt.HasValue ||
            !request.EndAt.HasValue)
        {
            throw new EventValidationException(
                "StartAt and EndAt are required.");
        }

        if (request.EndAt.Value <= request.StartAt.Value)
        {
            throw new EventValidationException(
                "EndAt must be later than StartAt.");
        }
    }

    private static Event ToEvent(
        int id,
        EventRequest request)
    {
        return new Event
        {
            Id = id,
            Title = request.Title!.Trim(),
            Description = request.Description,
            StartAt = request.StartAt!.Value,
            EndAt = request.EndAt!.Value
        };
    }

    private static EventResponse ToResponse(Event item)
    {
        return new EventResponse(
            item.Id,
            item.Title,
            item.Description,
            item.StartAt,
            item.EndAt);
    }
}