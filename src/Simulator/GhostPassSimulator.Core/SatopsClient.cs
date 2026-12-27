using System.Net;
using System.Net.Http.Json;

namespace GhostPassSimulator.Core;

public class SatopsApiException(string message) : Exception(message);

public interface IGhostReporter
{
    /// <summary>Raporu gönderir. Oturum API'de artık etkin değilse false döner.</summary>
    Task<bool> ReportAsync(Guid sessionId, GhostReport report, CancellationToken cancellationToken);
}

/// <summary>Simülatörün tek ağ bağlantısı: Satops API'nin GhostPass uçları.</summary>
public sealed class SatopsClient : IGhostReporter, IDisposable
{
    private readonly HttpClient _http;

    public SatopsClient(string apiUrl)
    {
        _http = new HttpClient { BaseAddress = new Uri(apiUrl.TrimEnd('/') + "/api/GhostPass/"), Timeout = TimeSpan.FromSeconds(30) };
    }

    /// <summary>Sunucu saati ile bu bilgisayarın saati arasındaki fark. AOS sunucu saatine göre beklenir.</summary>
    public TimeSpan ClockOffset { get; private set; }

    public async Task<IReadOnlyList<GhostCandidate>> GetCandidatesAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync("candidates", cancellationToken);
        await EnsureSuccess(response);
        ReadClock(response);
        return await response.Content.ReadFromJsonAsync<List<GhostCandidate>>(cancellationToken) ?? [];
    }

    public async Task<GhostSession?> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync("active", cancellationToken);
        await EnsureSuccess(response);
        return response.StatusCode == HttpStatusCode.NoContent ? null : await response.Content.ReadFromJsonAsync<GhostSession>(cancellationToken);
    }

    public async Task<GhostSession> TriggerAsync(GhostTrigger trigger, CancellationToken cancellationToken = default)
    {
        using var response = await _http.PostAsJsonAsync("trigger", trigger, cancellationToken);
        await EnsureSuccess(response);
        ReadClock(response);
        return (await response.Content.ReadFromJsonAsync<GhostSession>(cancellationToken))!;
    }

    public async Task CancelAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        using var response = await _http.PostAsync($"{sessionId}/cancel", null, cancellationToken);
        if (response.StatusCode != HttpStatusCode.NotFound) await EnsureSuccess(response);
    }

    public async Task<bool> ReportAsync(Guid sessionId, GhostReport report, CancellationToken cancellationToken)
    {
        using var response = await _http.PostAsJsonAsync($"{sessionId}/report", report, cancellationToken);
        if (response.StatusCode == HttpStatusCode.Conflict) return false;
        response.EnsureSuccessStatusCode();
        return true;
    }

    public void Dispose() => _http.Dispose();

    private void ReadClock(HttpResponseMessage response)
    {
        if (response.Headers.Date is not { } date) return;
        // Date başlığı saniye hassasiyetindedir; küçük farklar gürültüdür.
        var offset = date.UtcDateTime.AddSeconds(0.5) - DateTime.UtcNow;
        ClockOffset = offset.Duration() > TimeSpan.FromSeconds(2) ? offset : TimeSpan.Zero;
    }

    private static async Task EnsureSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;

        var body = (await response.Content.ReadAsStringAsync()).Trim().Trim('"');
        var readable = (int)response.StatusCode < 500 && body.Length is > 0 and < 300 && !body.StartsWith('<') && !body.StartsWith('{');
        throw new SatopsApiException(readable ? body : $"Satops API hata döndürdü (HTTP {(int)response.StatusCode}).");
    }
}
