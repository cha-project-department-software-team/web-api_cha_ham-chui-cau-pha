using Backend.Models.Entities; // Ensure this namespace is correct and matches your project structure.
using Backend.Infrastructure.Data;
using Backend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Hello World!");
    }
}
[Route("api/digital")]
public class DigitalSignalController : ControllerBase
{
    private readonly AppDbContext _db;

    public DigitalSignalController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("update-rule")] // Gán lỗi cho các tín hiệu số
    public async Task<IActionResult> UpdateRule(UpdateErrorRuleDto dto)
    {
        var signal = await _db.DigitalSignals
            .FirstOrDefaultAsync(x =>
                x.Station == dto.Station &&
                x.Device == dto.Device &&
                x.Name == dto.Name);

        if (signal == null)
            return NotFound();

        signal.ErrorTriggerStatus = dto.ErrorTriggerStatus;

        if (signal.ErrorTriggerStatus == 3)
            signal.IsErrorActive = false;
        else
            signal.IsErrorActive =
                signal.Status == signal.ErrorTriggerStatus;

        await _db.SaveChangesAsync();

        return Ok(signal);
    }
}
