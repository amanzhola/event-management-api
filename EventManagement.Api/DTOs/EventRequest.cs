using System.ComponentModel.DataAnnotations;

namespace EventManagement.Api.DTOs;

public sealed class EventRequest : IValidatableObject
{
    [Required(ErrorMessage = "Title is required.")]
    public string? Title { get; init; }

    public string? Description { get; init; }

    [Required(ErrorMessage = "StartAt is required.")]
    public DateTime? StartAt { get; init; }

    [Required(ErrorMessage = "EndAt is required.")]
    public DateTime? EndAt { get; init; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (StartAt.HasValue &&
            EndAt.HasValue &&
            EndAt.Value <= StartAt.Value)
        {
            yield return new ValidationResult(
                "EndAt must be later than StartAt.",
                new[] { nameof(EndAt) });
        }
    }
}