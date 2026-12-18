
using PortariaFacil.API.DTOs;
using PortariaFacil.API.Repositories;

namespace PortariaFacil.API.Services;

public class AuthService
{
    private readonly AuthRepository _repository;
    private readonly TokenService _tokenService;

    public AuthService(
        AuthRepository repository,
        TokenService tokenService)
    {
        _repository = repository;
        _tokenService = tokenService;
    }

    public async Task<object?> LoginAsync(LoginRequest request)
    {
        var usuario = await _repository.BuscarPorEmailAsync(
            request.Email.Trim()
        );

        if (usuario == null ||
            !usuario.Ativo ||
            !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
        {
            return null;
        }

        var perfil = NormalizarPerfil(usuario.Perfil);
        var token = _tokenService.GenerateToken(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            perfil,
            usuario.UnidadeId
        );
        return new
        {
            token,
            usuario = new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                Perfil = perfil,
                usuario.UnidadeId
            }
        };
    }

    public async Task<int> CadastrarAsync(CadastroRequest request)
    {
        if (!request.AceitouPoliticaPrivacidade)
            throw new InvalidOperationException(
                "É necessário confirmar a leitura da Política de Privacidade."
            );

        var perfilInformado = request.Perfil.Trim();
        string perfil;

        if (perfilInformado.Equals("Sindico", StringComparison.OrdinalIgnoreCase) ||
            perfilInformado.Equals("PortariaSindico", StringComparison.OrdinalIgnoreCase))
        {
            if (await _repository.ContarAdminsAsync() > 0)
                throw new InvalidOperationException("O cadastro de síndico já foi realizado. Solicite autorização à administração.");

            perfil = "PortariaSindico";
        }
        else if (perfilInformado.Equals("Morador", StringComparison.OrdinalIgnoreCase))
        {
            perfil = "Morador";
        }
        else if (perfilInformado.Equals("Portaria", StringComparison.OrdinalIgnoreCase) ||
                 perfilInformado.Equals("Funcionario", StringComparison.OrdinalIgnoreCase) ||
                 perfilInformado.Equals("Funcionário", StringComparison.OrdinalIgnoreCase))
        {
            perfil = "Portaria";
        }
        else
        {
            throw new ArgumentException("Selecione um perfil válido.");
        }

        int? unidadeId = null;
        if (perfil == "Morador")
        {
            if (!request.UnidadeId.HasValue ||
                !await _repository.UnidadeExisteAsync(request.UnidadeId.Value))
            {
                throw new ArgumentException(
                    "Selecione uma unidade ativa para o morador."
                );
            }

            unidadeId = request.UnidadeId.Value;
        }

        var senhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        return await _repository.CriarUsuarioAsync(
    request.Nome.Trim(),
    request.Email.Trim().ToLowerInvariant(),
    request.Telefone?.Trim(),
    senhaHash,
    perfil,
    unidadeId,
    "1.0",
    DateTime.UtcNow
);
    }

    public async Task<int> CriarPrimeiroAdminAsync(
        SetupAdminRequest request)
    {
        if (await _repository.ContarAdminsAsync() > 0)
        {
            throw new InvalidOperationException(
                "O administrador inicial já foi criado."
            );
        }

        var senhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        return await _repository.CriarUsuarioAsync(
            request.Nome.Trim(),
            request.Email.Trim().ToLowerInvariant(),
            null,
            senhaHash,
            "PortariaSindico",
            null
        );
    }

    public async Task<int> CriarMoradorAsync(
        CriarMoradorRequest request)
    {
        if (!await _repository.UnidadeExisteAsync(request.UnidadeId))
        {
            throw new ArgumentException("Unidade não encontrada ou inativa.");
        }

        var senhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        return await _repository.CriarUsuarioAsync(
            request.Nome.Trim(),
            request.Email.Trim().ToLowerInvariant(),
            request.Telefone?.Trim(),
            senhaHash,
            "Morador",
            request.UnidadeId
        );
    }

    private static string NormalizarPerfil(string perfil)
    {
        return perfil.Equals("Funcionario", StringComparison.OrdinalIgnoreCase)
            ? "Portaria"
            : perfil;
    }
}
