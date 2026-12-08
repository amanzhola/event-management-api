using EventManagement.Api.DTOs;
using EventManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("events")]
[Produces("application/json")]
public sealed class EventsController : ControllerBase
{
    private readonly IEventService _service;

    public EventsController(IEventService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<EventResponse>),
        StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<EventResponse>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(EventResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public ActionResult<EventResponse> GetById(int id)
    {
        var item = _service.GetById(id);

        if (item is null)
        {
            return EventNotFound(id);
        }

        return Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(EventResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    public ActionResult<EventResponse> Create(
        [FromBody] EventRequest request)
    {
        var created = _service.Create(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(
        typeof(EventResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public ActionResult<EventResponse> Update(
        int id,
        [FromBody] EventRequest request)
    {
        var updated = _service.Update(id, request);

        if (updated is null)
        {
            return EventNotFound(id);
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        if (!_service.Delete(id))
        {
            return EventNotFound(id);
        }

        return NoContent();
    }

    private ObjectResult EventNotFound(int id)
    {
        return Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Event not found.",
            detail: $"Event with ID {id} was not found.");
    }
}