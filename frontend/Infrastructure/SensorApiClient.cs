using System.Net.Http.Json;
using System.Text.Json;
using otmi_arayuz.Application;
using otmi_arayuz.Domain;

namespace otmi_arayuz.Infrastructure;

public sealed class SensorApiClient : ISensorApiClient
{
    private readonly HttpClient httpClient;
    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public SensorApiClient(string baseUrl)
    {
        httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(3)
        };
    }

    public async Task<IReadOnlyList<Room>> GetRoomsAsync()
    {
        RoomsResponse? response = await GetAsync<RoomsResponse>("/api/rooms");
        return response?.rooms ?? [];
    }

    public async Task<IReadOnlyList<SensorData>> GetLatestSensorsAsync()
    {
        SensorResponse? response = await GetAsync<SensorResponse>("/api/sensors/latest");
        return response?.data ?? [];
    }

    public async Task<IReadOnlyList<SensorLog>> GetRecentSensorLogsAsync(int limit)
    {
        SensorLogsResponse? response = await GetAsync<SensorLogsResponse>(
            $"/api/sensors/recent?limit={limit}"
        );
        return response?.data ?? [];
    }

    public async Task<IReadOnlyList<SensorLog>> GetSensorHistoryAsync(int roomId, int limit)
    {
        SensorLogsResponse? response = await GetAsync<SensorLogsResponse>(
            $"/api/sensors/history/{roomId}?limit={limit}"
        );
        return response?.data ?? [];
    }

    public async Task<ThresholdSettings?> GetThresholdSettingsAsync()
    {
        ThresholdSettingsResponse? response = await GetAsync<ThresholdSettingsResponse>(
            "/api/settings/thresholds"
        );
        return response?.settings;
    }

    public async Task<ThresholdSettings?> SaveThresholdSettingsAsync(ThresholdSettings settings)
    {
        using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
            "/api/settings/thresholds",
            settings,
            jsonOptions
        );
        await EnsureSuccessAsync(response);
        ThresholdSettingsResponse? result = await response.Content.ReadFromJsonAsync<ThresholdSettingsResponse>(jsonOptions);
        return result?.settings;
    }

    public async Task AddRoomAsync(string roomName, string location)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
            "/api/rooms",
            new { oda_adi = roomName, konum = location },
            jsonOptions
        );
        await EnsureSuccessAsync(response);
    }

    public async Task UpdateRoomAsync(int roomId, string roomName, string location)
    {
        using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
            $"/api/rooms/{roomId}",
            new { oda_adi = roomName, konum = location },
            jsonOptions
        );
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteRoomAsync(int roomId)
    {
        using HttpResponseMessage response = await httpClient.DeleteAsync($"/api/rooms/{roomId}");
        await EnsureSuccessAsync(response);
    }

    private async Task<T?> GetAsync<T>(string path)
    {
        using HttpResponseMessage response = await httpClient.GetAsync(path);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>(jsonOptions);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        string body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            $"API isteği başarısız ({(int)response.StatusCode} {response.ReasonPhrase}). {body}"
        );
    }

    public void Dispose() => httpClient.Dispose();
}

internal sealed class RoomsResponse
{
    public string status { get; set; } = string.Empty;
    public int count { get; set; }
    public List<Room> rooms { get; set; } = [];
}

internal sealed class SensorResponse
{
    public string status { get; set; } = string.Empty;
    public int count { get; set; }
    public List<SensorData> data { get; set; } = [];
}

internal sealed class SensorLogsResponse
{
    public string status { get; set; } = string.Empty;
    public int count { get; set; }
    public List<SensorLog> data { get; set; } = [];
}

internal sealed class ThresholdSettingsResponse
{
    public string status { get; set; } = string.Empty;
    public string message { get; set; } = string.Empty;
    public ThresholdSettings? settings { get; set; }
}
