using otmi_arayuz.Domain;

namespace otmi_arayuz.Application;

public interface ISensorApiClient : IDisposable
{
    Task<IReadOnlyList<Room>> GetRoomsAsync();
    Task<IReadOnlyList<SensorData>> GetLatestSensorsAsync();
    Task<IReadOnlyList<SensorLog>> GetRecentSensorLogsAsync(int limit);
    Task<IReadOnlyList<SensorLog>> GetSensorHistoryAsync(int roomId, int limit);
    Task<ThresholdSettings?> GetThresholdSettingsAsync();
    Task<ThresholdSettings?> SaveThresholdSettingsAsync(ThresholdSettings settings);
    Task AddRoomAsync(string roomName, string location);
    Task UpdateRoomAsync(int roomId, string roomName, string location);
    Task DeleteRoomAsync(int roomId);
}
