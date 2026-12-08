using EventManagement.Api.DTOs;

namespace EventManagement.Api.Services;

public interface IEventService
{
    IReadOnlyList<EventResponse> GetAll();

    EventResponse? GetById(int id);

    EventResponse Create(EventRequest request);

    EventResponse? Update(
        int id,
        EventRequest request);

    bool Delete(int id);
}