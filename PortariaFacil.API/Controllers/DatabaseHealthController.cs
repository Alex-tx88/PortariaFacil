
using Dapper;
using Microsoft.AspNetCore.Mvc;
using PortariaFacil.API.Data;

namespace PortariaFacil.API.Controllers;

[ApiController]
[Route("api/health")]
public class DatabaseHealthController : ControllerBase
{
    private readonly DatabaseConnection _database;
    private readonly IWebHostEnvironment _environment;

    public DatabaseHealthController(
        DatabaseConnection database,
        IWebHostEnvironment environment)
    {
        _database = database;
        _environment = environment;
    }

    [HttpGet("database")]
    public async Task<IActionResult> CheckDatabase()
    {
        // Este endpoint só pode ser utilizado no ambiente de desenvolvimento.
        if (!_environment.IsDevelopment())
            return NotFound();

        await using var connection = _database.CreateConnection();

        var result = await connection.QuerySingleAsync<DatabaseInfo>(
            """
            SELECT
                DATABASE() AS DatabaseName,
                VERSION() AS ServerVersion,
                @@port AS Port;
            """
        );

        return Ok(new
        {
            status = "Conexão com MySQL realizada com sucesso!",
            database = result.DatabaseName,
            version = result.ServerVersion,
            port = result.Port
        });
    }

    private sealed class DatabaseInfo
    {
        public string DatabaseName { get; set; } = string.Empty;
        public string ServerVersion { get; set; } = string.Empty;
        public int Port { get; set; }
    }
}
