namespace HomeMS.Domain.Entities;

public class Device
{
    public string Id { get; set; } = string.Empty; 
    public string Name { get; set; } = "ESP32-Sensor-Node";
    public string Status { get; set; } = "Offline"; 
    public DateTime LastPing { get; set; } = DateTime.UtcNow;

    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;

    // In Month 2, Telemetry logs (Temp/Smoke values) will link here
    // public ICollection<TelemetryLog> Logs { get; set; } = new List<TelemetryLog>();
}