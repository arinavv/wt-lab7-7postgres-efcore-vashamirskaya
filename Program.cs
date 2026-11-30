using Microsoft.EntityFrameworkCore;
using wt_lab7_7postgres_efcore_vashamirskaya.Data;
using wt_lab7_7postgres_efcore_vashamirskaya.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");

if (!string.IsNullOrWhiteSpace(databaseUrl))
{
    var uri = new Uri(databaseUrl);
    var userInfo = uri.UserInfo.Split(':', 2);
    var dbPort = uri.Port > 0 ? uri.Port : 5432;
    var dbName = uri.AbsolutePath.TrimStart('/');

    connectionString =
        $"Host={uri.Host};Port={dbPort};Database={dbName};" +
        $"Username={Uri.UnescapeDataString(userInfo[0])};Password={Uri.UnescapeDataString(userInfo[1])};" +
        "SSL Mode=Require;Trust Server Certificate=true;";
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Minimal API работает!");

app.MapGet("/api/info", () => new
{
    Application = "Web Technologies",
    Technology = "ASP.NET Core Minimal API",
    Version = "1.0"
});

app.MapGet("/api/accounts", async (string? search, AppDbContext db) =>
{
    var query = db.Accounts.AsQueryable();
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(x => x.OwnerName.ToLower().Contains(search.ToLower()));
    }
    var accounts = await query.ToListAsync();
    return Results.Ok(accounts);
});

app.MapGet("/api/accounts/{id}", async (int id, AppDbContext db) =>
{
    var account = await db.Accounts.FirstOrDefaultAsync(x => x.Id == id);
    if (account == null) return Results.NotFound();
    return Results.Ok(account);
});

app.MapPost("/api/accounts", async (BankAccount account, AppDbContext db) =>
{
    db.Accounts.Add(account);
    await db.SaveChangesAsync();
    return Results.Created($"/api/accounts/{account.Id}", account);
});

app.MapPut("/api/accounts/{id}", async (int id, BankAccount updatedAccount, AppDbContext db) =>
{
    var account = await db.Accounts.FirstOrDefaultAsync(x => x.Id == id);
    if (account == null) return Results.NotFound();

    account.OwnerName = updatedAccount.OwnerName;
    account.Balance = updatedAccount.Balance;
    account.AccountType = updatedAccount.AccountType;
    account.IsActive = updatedAccount.IsActive;
    await db.SaveChangesAsync();
    return Results.Ok(account);
});

app.MapDelete("/api/accounts/{id}", async (int id, AppDbContext db) =>
{
    var account = await db.Accounts.FirstOrDefaultAsync(x => x.Id == id);
    if (account == null) return Results.NotFound();

    db.Accounts.Remove(account);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapGet("/api/accounts/filter", async (AppDbContext db) =>
{
    var accounts = await db.Accounts.Where(x => x.Balance > 1000).ToListAsync();
    return Results.Ok(accounts);
});

app.MapGet("/api/accounts/sorted", async (AppDbContext db) =>
{
    var accounts = await db.Accounts.OrderBy(x => x.Balance).ToListAsync();
    return Results.Ok(accounts);
});

app.MapGet("/api/accounts/active", async (AppDbContext db) =>
{
    var accounts = await db.Accounts.Where(x => x.IsActive == true).OrderBy(x => x.OwnerName).ToListAsync();
    return Results.Ok(accounts);
});

app.MapGet("/api/accounts/credit-vip", async (AppDbContext db) =>
{
    var accounts = await db.Accounts.Where(x => x.AccountType == "Кредитный" || x.AccountType == "VIP").ToListAsync();
    return Results.Ok(accounts);
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "10001";
app.Run($"http://0.0.0.0:{port}");