
using PortariaFacil.API.DTOs;
using PortariaFacil.API.Repositories;

namespace PortariaFacil.API.Services;

public class UnidadeService
{
    private readonly UnidadeRepository _repository;

    public UnidadeService(UnidadeRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Unidade>> ListarAsync()
    {
        return _repository.ListarAsync();
    }

    public Task<IEnumerable<Unidade>> ListarAtivasAsync()
    {
        return _repository.ListarAtivasAsync();
    }

    public Task<Unidade?> BuscarPorIdAsync(int id)
    {
        return _repository.BuscarPorIdAsync(id);
    }

    public async Task<int> CriarAsync(CriarUnidadeRequest request)
    {
        return await _repository.CriarAsync(
            request.Identificacao.Trim(),
            request.Bloco?.Trim()
        );
    }

    public async Task<bool> AtualizarAsync(
        int id,
        AtualizarUnidadeRequest request)
    {
        if (await _repository.BuscarPorIdAsync(id) == null)
            return false;

        return await _repository.AtualizarAsync(
            id,
            request.Identificacao.Trim(),
            request.Bloco?.Trim(),
            request.Ativa
        );
    }

    public Task<IEnumerable<MoradorResumo>> ListarMoradoresAsync()
    {
        return _repository.ListarMoradoresAsync();
    }
}
