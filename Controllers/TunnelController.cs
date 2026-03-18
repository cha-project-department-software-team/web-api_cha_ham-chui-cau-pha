using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading;
//﻿using Backend.Infrastructure.Data;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/tunnel")]
public class TunnelController : ControllerBase
{
    private readonly AppDbContext _db;


    // Static fields to hold the last values and update time per station
    private static readonly Dictionary<string, (double waterLevel, double rainSensor, DateTime lastUpdate)> _randomState = new();
    private static readonly object _lock = new();


    public TunnelController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("{station}")]
    public async Task<IActionResult> GetTunnelInfo(string station)
    {
        var digital = await _db.DigitalSignals
            .Where(x => x.Station == station)

            .ToListAsync(); // Ensure Microsoft.EntityFrameworkCore is referenced for this method

       


        var pump1 = digital.FirstOrDefault(x => x.Name == "RL21");
        var pump2 = digital.FirstOrDefault(x => x.Name == "RL22_1");
        var generator = digital.FirstOrDefault(x => x.Name == "P24");

        string pumpStatus = "Tắt";

        if (pump1?.Status == 1 && pump2?.Status == 1)
            pumpStatus = "Bơm 1 và 2 đang hoạt động";
        else if (pump1?.Status == 1)
            pumpStatus = "Bơm 1 đang hoạt động";
        else if (pump2?.Status == 1)
            pumpStatus = "Bơm 2 đang hoạt động";


        // Simulate waterLevel and rainSensor with small random changes every 10s
        double waterLevel, rainSensor;
        DateTime now = DateTime.UtcNow;

        lock (_lock)
        {
            if (!_randomState.TryGetValue(station, out var state) || (now - state.lastUpdate).TotalSeconds > 10)
            {
                var rand = new Random(Guid.NewGuid().GetHashCode());
                // If first time, start with base values
                waterLevel = state.waterLevel == 0 ? 1.85 : state.waterLevel;
                rainSensor = state.rainSensor == 0 ? 2.0 : state.rainSensor;
                // Small random delta
                waterLevel += rand.NextDouble() * 0.04 - 0.02; // ±0.02
                rainSensor += rand.NextDouble() * 0.2 - 0.1;   // ±0.1
                // Clamp values to reasonable range
                waterLevel = Math.Clamp(waterLevel, 1.7, 2.1);
                rainSensor = Math.Clamp(rainSensor, 0, 10);
                _randomState[station] = (waterLevel, rainSensor, now);
            }
            else
            {
                waterLevel = state.waterLevel;
                rainSensor = state.rainSensor;
            }
        }

        var result = new
        {
            station = station,
            waterLevel = Math.Round(waterLevel, 2),
            pumpStatus = pumpStatus,
            generator = generator?.Status == 1 ? "ON" : "OFF",
            rainSensor = Math.Round(rainSensor, 1),
            lastUpdate = now
        };

        return Ok(result);
    }
}