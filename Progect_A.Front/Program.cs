using Progect_A.Front.Components;
using Progect_A.Front.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient("API", client =>
{
    client.BaseAddress = new Uri("https://localhost:7225/");
});
builder.Services.AddScoped<ConferenceApiService>();
builder.Services.AddScoped<ConferenceStatusApiService>();
builder.Services.AddScoped<VenueApiService>();
builder.Services.AddScoped<OrganizationApiService>();
builder.Services.AddScoped<PersonApiService>();
builder.Services.AddScoped<CommitteeApiService>();
builder.Services.AddScoped<MembershipApiService>();
builder.Services.AddScoped<ConferenceVenueApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
