using Microsoft.EntityFrameworkCore;
using Progect_A.Infrastructure.Data;
using Progect_A.Domain.Interfaces;
using Progect_A.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Context>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "Строка подключения DefaultConnection не настроена.")));

// Add services to the container.
builder.Services.AddScoped<IConferenceStatusRepository, ConferenceStatusRepository>();
builder.Services.AddScoped<IVenueRepository, VenueRepository>();
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<ICommitteeRepository, CommitteeRepository>();
builder.Services.AddScoped<
    ICommitteeMembershipRepository,
    CommitteeMembershipRepository>();
builder.Services.AddScoped<IConferenceRepository, ConferenceRepository>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider.GetRequiredService<Context>();
    var canConnect = await context.Database.CanConnectAsync();

    Console.WriteLine(canConnect
        ? "Подключение к PostgreSQL успешно!"
        : "Не удалось подключиться к PostgreSQL.");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
