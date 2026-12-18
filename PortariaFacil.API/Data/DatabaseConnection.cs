
using MySqlConnector;

namespace PortariaFacil.API.Data;

public class DatabaseConnection
{
    private readonly IConfiguration _configuration;

    public DatabaseConnection(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public MySqlConnection CreateConnection()
    {
        var connectionString = _configuration
            .GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "A conexão com o banco de dados não foi configurada."
            );
        }

        return new MySqlConnection(connectionString);
    }
}
