using Teste.Application.DTOs;

namespace Teste.Application.Interfaces;

public interface IOrcamentoService
{
    Task<OrcamentoDto> Add(OrcamentoDto orcamentoDto);
}