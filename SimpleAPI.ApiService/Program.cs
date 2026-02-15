using Microsoft.EntityFrameworkCore;
using SimpleAPI.ApiService.Data;
using SimpleAPI.ApiService.Models;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("appdb")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.MapPost("/products", async (Product product, AppDbContext db) =>
{
    db.Items.Add(product);
    await db.SaveChangesAsync();
    return Results.Created($"/products/{product.Id}", product);
});

app.MapGet("/products", async (AppDbContext db) =>
{
    return await db.Items.ToListAsync();
});

app.MapDefaultEndpoints();

app.Run();

