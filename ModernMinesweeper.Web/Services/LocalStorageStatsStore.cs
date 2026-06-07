using Microsoft.JSInterop;
using ModernMinesweeper.Models;
using ModernMinesweeper.Services;

namespace ModernMinesweeper.Web.Services;

/// <summary>
/// Persists statistics to the browser's <c>localStorage</c>. Uses the
/// synchronous in-process JS runtime (available in Blazor WebAssembly) so the
/// shared <see cref="IStatsStore"/> contract can stay synchronous.
/// </summary>
public sealed class LocalStorageStatsStore : IStatsStore
{
    private const string Key = "modernminesweeper.stats";

    private readonly IJSInProcessRuntime _js;

    public LocalStorageStatsStore(IJSRuntime js)
    {
        // In Blazor WebAssembly the runtime is always in-process.
        _js = (IJSInProcessRuntime)js;
    }

    public StatsData Load()
    {
        try
        {
            string? json = _js.Invoke<string?>("localStorage.getItem", Key);
            return StatsSerializer.Deserialize(json);
        }
        catch (Exception)
        {
            return StatsSerializer.Deserialize(null);
        }
    }

    public void Save(StatsData data)
    {
        try
        {
            _js.InvokeVoid("localStorage.setItem", Key, StatsSerializer.Serialize(data));
        }
        catch (Exception)
        {
            // Best-effort; ignore storage failures (e.g. private mode quota).
        }
    }
}
