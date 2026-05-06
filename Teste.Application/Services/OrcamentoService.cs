using Teste.Application.DTOs;
using Teste.Application.Interfaces;
using Teste.Domain.Entity;

namespace Teste.Application.Services;

public class OrcamentoService : IOrcamentoService
{
    public async Task<OrcamentoDto> Add(OrcamentoDto orcamentoDto)
    {   
        
        //Simulação de processo assincrono
        await Task.Delay(100);
        var itensModel = orcamentoDto.Itens.Select(x => x.ToModel()).ToList();
        
        Orcamento orcamento = new Orcamento(
            orcamentoDto.VeiculoId, 
            orcamentoDto.ClienteId, 
            itensModel
        );
        return orcamento.ToDto();
    }
}