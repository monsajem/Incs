using Hesab2.Components;
using Hesab2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<AccountingStore>(services =>
{
    var environment = services.GetRequiredService<IWebHostEnvironment>();
    return new AccountingStore(Path.Combine(environment.ContentRootPath, "App_Data"));
});
builder.Services.AddSingleton<AccountingService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
    app.UseHsts();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapGet("/backup", (AccountingStore store) =>
    Results.File(store.ReadBackup(), "application/octet-stream",
        $"hesab2-backup-{DateTime.UtcNow:yyyyMMdd-HHmmss}.bin"));

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
