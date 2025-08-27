using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourierService.Models;

public class TrackingEvent
{
    public int Id { get; set; }

    [Required]
    public int ShipmentId { get; set; }

    [ForeignKey(nameof(ShipmentId))]
    public Shipment Shipment { get; set; } = default!;

    [Required, StringLength(120)]
    public string Status { get; set; } = default!;

    [StringLength(120)]
    public string? Location { get; set; }

    public DateTime EventTime { get; set; } = DateTime.UtcNow;

    [StringLength(400)]
    public string? Notes { get; set; }
}
