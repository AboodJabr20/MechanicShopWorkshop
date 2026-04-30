using Microsoft.JSInterop;

namespace MechanicShop.Client.Services;

public sealed class TimeZoneService(IJSRuntime js)
{
    private readonly IJSRuntime _js = js;
    private string? _cachedTimeZone;

    public async Task<string> GetLocalTimeZoneAsync()
    {
        // Cache the timezone — it never changes during a session
        _cachedTimeZone ??= await _js.InvokeAsync<string>("getLocalTimeZone");
        return _cachedTimeZone;
    }
}