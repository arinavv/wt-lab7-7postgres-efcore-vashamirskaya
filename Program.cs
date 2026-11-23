// Исправление ошибки CS1022
using wt_lab6_6minimalapi_vashamirskaya.Data;
using wt_lab6_6minimalapi_vashamirskaya.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Minimal API работает после обновления!");

app.MapGet("/api/info", () => new { Application = "Web Technologies", Technology = "ASP.NET Core Minimal API", Version = "1.0" });

app.MapGet("/api/accounts", (string? search) =>
{
    var accounts = BankAccountStore.Accounts.AsEnumerable();
    if (!string.IsNullOrWhiteSpace(search))
        accounts = accounts.Where(x => x.OwnerName.Contains(search, StringComparison.OrdinalIgnoreCase));
    return Results.Ok(accounts);
});

app.MapGet("/api/accounts/{id}", (int id) =>
{
    var account = BankAccountStore.Accounts.FirstOrDefault(x => x.Id == id);
    if (account == null) return Results.NotFound();
    return Results.Ok(account);
});

app.MapPost("/api/accounts", (BankAccount account) =>
{
    if (string.IsNullOrWhiteSpace(account.OwnerName))
        return Results.BadRequest("Имя владельца не может быть пустым.");

    var newId = BankAccountStore.Accounts.Any() ? BankAccountStore.Accounts.Max(x => x.Id) + 1 : 1;
    account.Id = newId;
    BankAccountStore.Accounts.Add(account);
    return Results.Created($"/api/accounts/{account.Id}", account);
});

app.MapPut("/api/accounts/{id}", (int id, BankAccount updatedAccount) =>
{
    if (string.IsNullOrWhiteSpace(updatedAccount.OwnerName))
        return Results.BadRequest("Имя владельца не может быть пустым.");

    var account = BankAccountStore.Accounts.FirstOrDefault(x => x.Id == id);
    if (account == null) return Results.NotFound();

    account.OwnerName = updatedAccount.OwnerName;
    account.Balance = updatedAccount.Balance;
    account.AccountType = updatedAccount.AccountType;
    return Results.Ok(account);
});

app.MapDelete("/api/accounts/{id}", (int id) =>
{
    var account = BankAccountStore.Accounts.FirstOrDefault(x => x.Id == id);
    if (account == null) return Results.NotFound();

    BankAccountStore.Accounts.Remove(account);
    return Results.NoContent();
});

var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
app.Run($"http://0.0.0.0:{port}");