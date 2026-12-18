
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using PortariaFacil.API.DTOs;
using PortariaFacil.API.Services;

namespace PortariaFacil.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var resultado = await _authService.LoginAsync(request);

        if (resultado == null)
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        return Ok(resultado);
    }

    [AllowAnonymous]
    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar(CadastroRequest request)
    {
        try
        {
            var id = await _authService.CadastrarAsync(request);
            return Created("", new { mensagem = "Cadastro realizado com sucesso. Você já pode entrar.", id });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { mensagem = "Este e-mail já está cadastrado." });
        }
    }

    [AllowAnonymous]
    [HttpPost("esqueci-senha")]
    public async Task<IActionResult> SolicitarRecuperacao(SolicitarRecuperacaoRequest request, [FromServices] RecuperacaoSenhaService recuperacao)
    {
        try { await recuperacao.SolicitarAsync(request.Email); return Ok(new { mensagem = "Se existir uma conta com esse e-mail, enviaremos um link para redefinir a senha." }); }
        catch (InvalidOperationException ex) { return StatusCode(503, new { mensagem = ex.Message }); }
    }

   
[AllowAnonymous]
[HttpPost("redefinir-senha")]
public async Task<IActionResult> RedefinirSenha(
    RedefinirSenhaRequest request,
    [FromServices] RecuperacaoSenhaService recuperacao)
{
    var erro = await recuperacao.RedefinirAsync(
        request.Email,
        request.Token,
        request.NovaSenha);

    if (erro != null)
        return BadRequest(new { mensagem = erro });

    return Ok(new
    {
        mensagem = "Senha redefinida com sucesso. Você já pode entrar."
    });
}


    [AllowAnonymous]
    [HttpPost("setup-admin")]
    public async Task<IActionResult> SetupAdmin(
        SetupAdminRequest request)
    {
        try
        {
            var id = await _authService.CriarPrimeiroAdminAsync(request);

            return Created("", new
            {
                mensagem = "Administrador inicial criado com sucesso.",
                id
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { mensagem = "Este e-mail já está cadastrado." });
        }
    }

    [Authorize(Roles = "PortariaSindico")]
    [HttpPost("moradores")]
    public async Task<IActionResult> CriarMorador(
        CriarMoradorRequest request)
    {
        try
        {
            var id = await _authService.CriarMoradorAsync(request);

            return Created("", new
            {
                mensagem = "Morador cadastrado com sucesso.",
                id
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict(new { mensagem = "Este e-mail já está cadastrado." });
        }
    }
}
