using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthCheckController : ControllerBase
{
    private static readonly TimeSpan DatabaseTimeout = TimeSpan.FromSeconds(5);

    private readonly StoreContext _context;
    private readonly ILogger<HealthCheckController> _logger;

    public HealthCheckController(StoreContext context, ILogger<HealthCheckController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> CheckDatabaseAsync(CancellationToken cancellationToken)
    {
        // Report an unreachable database quickly instead of waiting for the SQL connection timeout
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(DatabaseTimeout);

        var isConnected = false;
        try
        {
            isConnected = await _context.Database.CanConnectAsync(timeout.Token);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "An error occurred while checking the database connection.");
        }

        if (!isConnected)
        {
            _logger.LogWarning("Health check failed: the database is not reachable.");
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { status = "Unhealthy", database = "Disconnected" });
        }

        return Ok(new { status = "Healthy", database = "Connected" });
    }
}
