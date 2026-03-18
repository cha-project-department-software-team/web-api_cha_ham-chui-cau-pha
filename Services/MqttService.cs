using Backend.Infrastructure.Data;
using Backend.Models.Entities;
using Backend.Models.Messages;
using Microsoft.EntityFrameworkCore;
using MQTTnet;
using System.Buffers;
using System.Text;
using System.Text.Json;

namespace Backend.Services;

public class MqttService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private IMqttClient? _client;
    private MqttClientOptions? _options;

    public MqttService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new MqttClientFactory();
        _client = factory.CreateMqttClient();

        _options = new MqttClientOptionsBuilder()
            .WithTcpServer("test.mosquitto.org", 1883)
            .WithClientId($"backend-{Guid.NewGuid()}")
            .WithCleanStart(true)
            .Build();

        // =========================
        // MQTT DISCONNECT HANDLER
        // =========================
        _client.DisconnectedAsync += async e =>
        {
            Console.WriteLine("MQTT disconnected");

            await Task.Delay(5000);

            try
            {
                Console.WriteLine("Reconnecting MQTT...");

                if (_client != null && _options != null)
                {
                    await _client.ConnectAsync(_options);
                    await _client.SubscribeAsync("CP/#");

                    Console.WriteLine("MQTT reconnected");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Reconnect failed: " + ex.Message);
            }
        };

        // =========================
        // MESSAGE RECEIVED
        // =========================
        _client.ApplicationMessageReceivedAsync += async e =>
        {
            try
            {
                var topic = e.ApplicationMessage.Topic;

                string payload = string.Empty;

                if (!e.ApplicationMessage.Payload.IsEmpty)
                {
                    payload = Encoding.UTF8.GetString(
                        e.ApplicationMessage.Payload.ToArray());
                }

                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                await HandleMessage(topic, payload, db);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Message processing error: " + ex.Message);
            }
        };

        try
        {
            await _client.ConnectAsync(_options, stoppingToken);
            await _client.SubscribeAsync("CP/#");

            Console.WriteLine("MQTT Connected");

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine("MQTT ERROR: " + ex.Message);
        }
    }

    private async Task HandleMessage(string topic, string payload, AppDbContext db)
    {
        var parts = topic.Split('/');

        if (parts.Length < 4)
            return;

        var station = parts[1];
        var type = parts[2];
        var device = parts[3];

        switch (type)
        {
            // =================================
            // DIGITAL DATA
            // =================================
            case "digital_data":

                var message = JsonSerializer.Deserialize<DigitalMessage>(payload);

                if (message?.digital_data == null)
                    break;

                // Query 1 lần
                var signals = await db.DigitalSignals
                    .Where(x => x.Station == station && x.Device == device)
                    .ToListAsync();

                foreach (var item in message.digital_data)
                {
                    var signal = signals.FirstOrDefault(x => x.Name == item.name);

                    if (signal == null)
                    {
                        signal = new DigitalSignal
                        {
                            Station = station,
                            Device = device,
                            Name = item.name ?? "",
                            CreatedAt = DateTime.UtcNow,
                            Status = item.status,
                            StatusWire = item.status_wire,
                            Timestamp = item.last_time_change,
                            ErrorTriggerStatus = 3,
                            IsErrorActive = false
                        };

                        db.DigitalSignals.Add(signal);
                        signals.Add(signal);
                    }

                    bool wasError = signal.IsErrorActive;

                    signal.Status = item.status;
                    signal.StatusWire = item.status_wire;
                    signal.Timestamp = item.last_time_change;

                    bool isErrorNow = false;

                    if (signal.ErrorTriggerStatus != 3 &&
                        signal.Status == signal.ErrorTriggerStatus)
                    {
                        isErrorNow = true;
                    }

                    signal.IsErrorActive = isErrorNow;

                    // ===== ERROR START =====
                    if (!wasError && isErrorNow)
                    {
                        db.ErrorLogs.Add(new ErrorLogs
                        {
                            Station = signal.Station,
                            Device = signal.Device,
                            ErrorCode = signal.ErrorCode,
                            ErrorDescription = signal.ErrorDescription,
                            ErrorLevel = signal.ErrorLevel,
                            StartTime = DateTime.UtcNow,
                            ProcessStatus = 0
                        });
                    }

                    // ===== ERROR END =====
                    if (wasError && !isErrorNow)
                    {
                        var log = await db.ErrorLogs
                            .Where(x =>
                                x.Station == signal.Station &&
                                x.Device == signal.Device &&
                                x.ErrorCode == signal.ErrorCode &&
                                x.ProcessStatus != 2)
                            .OrderByDescending(x => x.StartTime)
                            .FirstOrDefaultAsync();

                        if (log != null)
                        {
                            log.EndTime = DateTime.UtcNow;
                            log.ProcessStatus = 2;
                        }
                    }
                }

                break;

            // =================================
            // ANALOG DATA
            // =================================
            case "analog_data":

                var sensorType = device;

                var analog = JsonSerializer.Deserialize<AnalogMessage>(payload);

                if (analog == null)
                    break;

                var row = await db.AnalogSignals
                    .Where(x =>
                        x.Station == station &&
                        x.Name == sensorType)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.Value, analog.value)
                        .SetProperty(x => x.Timestamp, analog.timestamp)
                        .SetProperty(x => x.CreatedAt, DateTime.UtcNow));

                if (row == 0)
                {
                    db.AnalogSignals.Add(new AnalogSignal
                    {
                        Station = station,
                        Name = sensorType,
                        Value = analog.value,
                        Timestamp = analog.timestamp,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                break;

            // =================================
            // ERROR SYSTEM
            // =================================
            case "error":

                var error = JsonSerializer.Deserialize<ErrorSystem>(payload);

                if (error != null)
                {
                    error.Station = station;
                    db.ErrorSystem.Add(error);
                }

                break;

            // =================================
            // STATUS
            // =================================
            case "status":

                var statusMsg = JsonSerializer.Deserialize<StatusMessage>(payload);

                if (statusMsg == null)
                    break;

                var status = await db.StationStatus
                    .FirstOrDefaultAsync(x =>
                        x.Station == station &&
                        x.Device == device);

                if (status == null)
                {
                    status = new Status
                    {
                        Station = station,
                        Device = device,
                        StatusName = statusMsg.status,
                        Timestamp = statusMsg.timestamp,
                        CreatedAt = DateTime.UtcNow,
                        LastSeen = DateTime.UtcNow,
                        IsOnline = true
                    };

                    db.StationStatus.Add(status);
                }
                else
                {
                    status.StatusName = statusMsg.status;
                    status.Timestamp = statusMsg.timestamp;
                    status.LastSeen = DateTime.UtcNow;
                    status.IsOnline = true;
                }

                break;
        }

        await db.SaveChangesAsync();
    }
}