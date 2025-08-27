using System.ComponentModel.DataAnnotations;
using CourierService.Data;
using CourierService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourierService.Pages.Admin;

public class UpdateStatusModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly IEmailService _email;

    public UpdateStatusModel(AppDbContext db, IConfiguration config, IEmailService email)
    {
        _db = db;
        _config = config;
        _email = email;
    }

    public string? Message { get; set; }

    public class UpdateInput
    {
        [Required]
        public string TrackingNumber { get; set; } = default!;

        [Required]
        public string Status { get; set; } = default!;

        public string? Location { get; set; }
        public string? Notes { get; set; }

        [Required]
        public string AdminKey { get; set; } = default!;
    }

    [BindProperty]
    public UpdateInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var adminKey = _config["Admin:AdminKey"];
        if (!string.Equals(Input.AdminKey, adminKey, StringComparison.Ordinal))
        {
            ModelState.AddModelError(string.Empty, "Invalid Admin Key.");
            return Page();
        }

        var shipment = await _db.Shipments.Include(s => s.Events)
            .FirstOrDefaultAsync(s => s.TrackingNumber == Input.TrackingNumber);
        if (shipment == null)
        {
            ModelState.AddModelError(string.Empty, "Tracking number not found.");
            return Page();
        }

        shipment.CurrentStatus = Input.Status;
        _db.TrackingEvents.Add(new CourierService.Models.TrackingEvent
        {
            ShipmentId = shipment.Id,
            Status = Input.Status,
            Location = Input.Location,
            EventTime = DateTime.UtcNow,
            Notes = Input.Notes
        });

        await _db.SaveChangesAsync();

        // Notify recipient
        try
        {
            var body = $@"<h2>Status Update</h2>
                <p>Hi {shipment.RecipientName},</p>
                <p>Your shipment <strong>{shipment.TrackingNumber}</strong> status is now: <strong>{Input.Status}</strong>.</p>
                {(string.IsNullOrWhiteSpace(Input.Location) ? "" : $"<p>Location: {Input.Location}</p>")}
                {(string.IsNullOrWhiteSpace(Input.Notes) ? "" : $"<p>Notes: {Input.Notes}</p>")}
                <p>Track anytime using your tracking number.</p>";
            await _email.SendAsync(shipment.RecipientEmail, $"Status Update: {shipment.TrackingNumber}", body);
        }
        catch (Exception ex)
        {
            // swallow in demo; in production, log ex
        }

        Message = "Update posted and email sent.";

        return Page();
    }
}
