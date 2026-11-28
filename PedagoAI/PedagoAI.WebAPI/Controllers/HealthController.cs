using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PedagoAI.Application.Common;
using PedagoAI.DataAccess.Context;

namespace PedagoAI.WebAPI.Controllers;

[ApiController]
[Route("api/v1/health")]
public class HealthController : ControllerBase
{
    private readonly PedagoDbContext _dbContext;

    public HealthController(PedagoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var dbConnected = false;
        try
        {
            dbConnected = await _dbContext.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            dbConnected = false;
        }

        var statusCode = dbConnected ? StatusCodes.Status200OK : StatusCodes.Status503ServiceUnavailable;
        return StatusCode(statusCode, ApiResponse<object>.Ok(new
        {
            status = dbConnected ? "Healthy" : "Degraded",
            database = dbConnected ? "Connected" : "Disconnected",
            service = "PedagoAI.WebAPI",
            utcTime = DateTime.UtcNow
        }));
    }
}
