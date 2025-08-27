using CourierService.Data;
using CourierService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CourierService.Pages;

public class TrackModel : PageModel
{
    private readonly AppDbContext _db;
    public TrackModel(AppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public string? TrackingNumber { get; set; }

    public Shipment? Shipment { get; set; }
    public List<TrackingEvent>? Events { get; set; }

    public async Task OnGetAsync()
    {
        if (!string.IsNullOrWhiteSpace(TrackingNumber))
        {
            Shipment = await _db.Shipments.Include(s => s.Events)
                .Where(s => s.TrackingNumber == TrackingNumber)
                .FirstOrDefaultAsync();

            if (Shipment != null)
            {
                Events = Shipment.Events.OrderByDescending(e => e.EventTime).ToList();
            }
        }
    }
}
