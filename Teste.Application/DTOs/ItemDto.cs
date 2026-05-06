using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Teste.Domain.Entity;

namespace Teste.Application.DTOs;
// DTO de Item
public class ItemDto
{   
    [Required(ErrorMessage = "Informe a descição.")]
    [MinLength(3, ErrorMessage = "Tamanho mínimo de 3 caracteres")]
    [MaxLength(200, ErrorMessage = "Tamanho máximo de 200 caracteres")]
    public string Descricao { get; set; } = String.Empty;
    
    [Required(ErrorMessage = "Informe a quantidade")]
    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
    [DefaultValue(1.0)]
    [Range(0.01, double.MaxValue, ErrorMessage = "Quantidade deve ser maior que 0")]
    public decimal Quantidade { get; set; }
    
    [Required(ErrorMessage = "Informe o valor")]
    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    [DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
    [DefaultValue(10.0)]
    [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser maior que 0")]
    public decimal ValorUnitario { get; set; }
}

public static partial class DtoExtensions
{
    public static Item ToModel(this ItemDto itemDto)
    {
        return new Item(itemDto.Descricao, itemDto.Quantidade, itemDto.ValorUnitario);
    }
    
    public static ItemDto ToDto(this Item item)
    {
        return new ItemDto()
        {
            Descricao = item.Descricao,
            Quantidade = item.Quantidade,
            ValorUnitario = item.ValorUnitario
        };
    }
}