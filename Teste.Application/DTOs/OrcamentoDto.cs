using System.ComponentModel.DataAnnotations;
using Teste.Domain.Entity;

namespace Teste.Application.DTOs;

// DTO de orçamento
public class OrcamentoDto
{   
    
    [Required(ErrorMessage = "Informe o cliente")]
    [Range(1, int.MaxValue, ErrorMessage = "Cliente inexistente ou não informado")]
    public int ClienteId { get; set; }
    
    
    [Required(ErrorMessage = "Informe o veiculo")]
    [Range(1, int.MaxValue, ErrorMessage = "Veiculo inexistente ou não informado")]
    public int VeiculoId { get; set; }
    
    [Required(ErrorMessage = "Informe os itens")]
    [MinLength(1, ErrorMessage = "O orçamento deve conter no mínimo 1 item.")]
    public List<ItemDto> Itens { get; set; } = new List<ItemDto>();
}

public static partial class DtoExtensions
{   
    // Faz o parse de model para DTO
    public static OrcamentoDto ToDto(this Orcamento orcamento)
    {
        return new OrcamentoDto()
        {
            ClienteId = orcamento.ClienteId,
            
            VeiculoId = orcamento.VeiculoId,
            Itens = orcamento.Itens.Select(x =>x.ToDto()).ToList()
        };
    }
}