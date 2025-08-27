using System.ComponentModel.DataAnnotations;
using CourierService.Data;
using CourierService.Models;
using CourierService.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourierService.Pages.Admin;

public class CreateShipmentModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly IEmailService _email;

    public CreateShipmentModel(AppDbContext db, IConfiguration config, IEmailService email)
    {
        _db = db;
        _config = config;
        _email = email;
    }

    public string? GeneratedTracking { get; set; }

    public class CreateInput
    {
        [Required, StringLength(120)]
        public string RecipientName { get; set; } = default!;

        [Required, EmailAddress]
        public string RecipientEmail { get; set; } = default!;

        [Required, StringLength(120)]
        public string Origin { get; set; } = default!;

        [Required, StringLength(120)]
        public string Destination { get; set; } = default!;

        [Required]
        public string AdminKey { get; set; } = default!;
    }

    [BindProperty]
    public CreateInput Input { get; set; } = new();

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

        string tracking = GenerateTrackingNumber();
        var shipment = new Shipment
        {
            TrackingNumber = tracking,
            RecipientName = Input.RecipientName,
            RecipientEmail = Input.RecipientEmail,
            Origin = Input.Origin,
            Destination = Input.Destination,
            CurrentStatus = "Created",
            CreatedAt = DateTime.UtcNow
        };

        _db.Shipments.Add(shipment);
        _db.TrackingEvents.Add(new TrackingEvent
        {
            Shipment = shipment,
            Status = "Created",
            Location = Input.Origin,
            EventTime = DateTime.UtcNow,
            Notes = "Shipment created."
        });

        await _db.SaveChangesAsync();

        GeneratedTracking = tracking;

        // Send confirmation email
        try
        {
            var body = $@"<h2>Shipment Created</h2>
                <p>Hi {shipment.RecipientName},</p>
                <p>Your shipment has been created. Your tracking number is <strong>{shipment.TrackingNumber}</strong>.</p>
                <p>Route: {shipment.Origin} → {shipment.Destination}</p>
                <p>You can track it on the website using this link with your tracking number:
                 <a href='https://www.freightdynamicslogistics.com'</a> https://www.freightdynamicslogistics.com</p>";
                
            await _email.SendAsync(shipment.RecipientEmail, $"Shipment Created: {shipment.TrackingNumber}", body);
        }
        catch (Exception ex)
        {
            // swallow in demo; in production, log ex
        }

        return Page();
    }

    private static string GenerateTrackingNumber()
    {
        var rand = new Random();
        var suffix = rand.Next(100000, 999999);
        return "TRK" + DateTime.UtcNow.ToString("yyyyMMdd") + suffix.ToString();
        // Example: TRK20250813123456
    }
}
