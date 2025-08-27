using CourierService.Data;
using CourierService.Services;
using CourierService.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

var app = builder.Build();

// Initialize database and seed a demo record if empty
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Shipments.Any())
    {
        var demo = new Shipment
        {
            TrackingNumber = "TRK" + DateTime.UtcNow.Ticks.ToString()[^8..],
            RecipientName = "Demo Customer",
            RecipientEmail = "you@example.com",
            Origin = "Lagos",
            Destination = "Abuja",
            CreatedAt = DateTime.UtcNow,
            CurrentStatus = "Created"
        };
        db.Shipments.Add(demo);
        db.TrackingEvents.Add(new TrackingEvent
        {
            Shipment = demo,
            Status = "Created",
            Location = "Lagos",
            EventTime = DateTime.UtcNow,
            Notes = "Shipment created (demo)."
        });
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

app.Run();
