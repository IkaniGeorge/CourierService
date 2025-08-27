using System.ComponentModel.DataAnnotations;

namespace CourierService.Models;

public class Shipment
{
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string TrackingNumber { get; set; } = default!;

    [Required, StringLength(120)]
    public string RecipientName { get; set; } = default!;

    [Required, EmailAddress, StringLength(200)]
    public string RecipientEmail { get; set; } = default!;

    [Required, StringLength(120)]
    public string Origin { get; set; } = default!;

    [Required, StringLength(120)]
    public string Destination { get; set; } = default!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required, StringLength(120)]
    public string CurrentStatus { get; set; } = "Created";

    public ICollection<TrackingEvent> Events { get; set; } = new List<TrackingEvent>();
}
