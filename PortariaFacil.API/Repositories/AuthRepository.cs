
using Dapper;
using PortariaFacil.API.Data;

namespace PortariaFacil.API.Repositories;

public class AuthRepository
{
    private readonly DatabaseConnection _database;

    public AuthRepository(DatabaseConnection database)
    {
        _database = database;
    }

    public async Task<UsuarioAuth?> BuscarPorEmailAsync(string email)
    {
        await using var connection = _database.CreateConnection();

        const string sql = """
            SELECT
                id AS Id,
                unidade_id AS UnidadeId,
                nome AS Nome,
                email AS Email,
                telefone AS Telefone,
                senha_hash AS SenhaHash,
                perfil AS Perfil,
                ativo AS Ativo
            FROM usuarios
            WHERE email = @Email
            LIMIT 1;
            """;

        return await connection.QuerySingleOrDefaultAsync<UsuarioAuth>(
            sql, new { Email = email }
        );
    }

    public async Task<int> ContarAdminsAsync()
    {
        await using var connection = _database.CreateConnection();

        return await connection.ExecuteScalarAsync<int>(
            """
            SELECT COUNT(*)
            FROM usuarios
            WHERE perfil = 'PortariaSindico';
            """
        );
    }

    public async Task<bool> UnidadeExisteAsync(int unidadeId)
    {
        await using var connection = _database.CreateConnection();

        return await connection.ExecuteScalarAsync<bool>(
            """
            SELECT EXISTS(
                SELECT 1 FROM unidades
                WHERE id = @UnidadeId AND ativa = TRUE
            );
            """,
            new { UnidadeId = unidadeId }
        );
    }

    public async Task<int> CriarUsuarioAsync(
    string nome,
    string email,
    string? telefone,
    string senhaHash,
    string perfil,
    int? unidadeId,
    string? politicaVersao = null,
    DateTime? politicaAceitaEm = null)
    {
        await using var connection = _database.CreateConnection();

        const string sql = """
    INSERT INTO usuarios
        (nome, email, telefone, senha_hash, perfil, unidade_id,
         politica_privacidade_versao, politica_privacidade_aceita_em)
    VALUES
        (@Nome, @Email, @Telefone, @SenhaHash, @Perfil, @UnidadeId,
         @PoliticaVersao, @PoliticaAceitaEm);

    SELECT LAST_INSERT_ID();
    """;

            return await connection.ExecuteScalarAsync<int>(sql, new
        {
            Nome = nome,
            Email = email,
            Telefone = telefone,
            SenhaHash = senhaHash,
            Perfil = perfil,
            UnidadeId = unidadeId,
            PoliticaVersao = politicaVersao,
            PoliticaAceitaEm = politicaAceitaEm
        });
    }

    public async Task CriarTokenRecuperacaoAsync(int usuarioId, string tokenHash, DateTime expiraEm)
    {
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        await connection.ExecuteAsync("UPDATE recuperacao_senha SET utilizado = TRUE WHERE usuario_id = @UsuarioId AND utilizado = FALSE;", new { UsuarioId = usuarioId }, transaction);
        await connection.ExecuteAsync("INSERT INTO recuperacao_senha (usuario_id, token_hash, expira_em) VALUES (@UsuarioId, @TokenHash, @ExpiraEm);", new { UsuarioId = usuarioId, TokenHash = tokenHash, ExpiraEm = expiraEm }, transaction);
        await transaction.CommitAsync();
    }

    public async Task<bool> RedefinirSenhaAsync(string email, string tokenHash, string novaSenhaHash)
    {
        await using var connection = _database.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        var tokenId = await connection.QuerySingleOrDefaultAsync<long?>(
            "SELECT r.id FROM recuperacao_senha r INNER JOIN usuarios u ON u.id = r.usuario_id WHERE u.email = @Email AND r.token_hash = @TokenHash AND r.utilizado = FALSE AND r.expira_em > UTC_TIMESTAMP() LIMIT 1 FOR UPDATE;",
            new { Email = email, TokenHash = tokenHash }, transaction);
        if (!tokenId.HasValue) { await transaction.RollbackAsync(); return false; }
        await connection.ExecuteAsync("UPDATE usuarios u INNER JOIN recuperacao_senha r ON r.usuario_id = u.id SET u.senha_hash = @SenhaHash WHERE r.id = @TokenId;", new { SenhaHash = novaSenhaHash, TokenId = tokenId.Value }, transaction);
        await connection.ExecuteAsync("UPDATE recuperacao_senha SET utilizado = TRUE WHERE usuario_id = (SELECT usuario_id FROM (SELECT usuario_id FROM recuperacao_senha WHERE id = @TokenId) x);", new { TokenId = tokenId.Value }, transaction);
        await transaction.CommitAsync();
        return true;
    }
}

public class UsuarioAuth
{
    public int Id { get; set; }
    public int? UnidadeId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string SenhaHash { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public bool Ativo { get; set; }
}
