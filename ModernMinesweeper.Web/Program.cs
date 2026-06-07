using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ModernMinesweeper.Services;
using ModernMinesweeper.ViewModels;
using ModernMinesweeper.Web;
using ModernMinesweeper.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Persistence backed by browser localStorage; the shared aggregation logic in
// StatsService is identical to the desktop app's.
builder.Services.AddScoped<IStatsStore, LocalStorageStatsStore>();
builder.Services.AddScoped<StatsService>(sp =>
{
    var stats = new StatsService(sp.GetRequiredService<IStatsStore>());
    stats.Load();
    return stats;
});

// A fresh timer per game view.
builder.Services.AddTransient<IGameTimer, BlazorGameTimer>();

await builder.Build().RunAsync();
