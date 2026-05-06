using Teste.Domain.Common;
using Teste.Domain.Validation;

namespace Teste.Domain.Entity;

public sealed class Item
{
    public string Descricao { get;  private set; } = String.Empty;
    public decimal Quantidade { get; private set; }
    public decimal ValorUnitario { get; private set; }

    public Item(string descricao, decimal quantidade, decimal valorUnitario)
    {   
        //Validacao de dominio, sets privados, para que sempre seja validado ao criar
       ValidateDomain(descricao, quantidade, valorUnitario);
    }
    
    private void ValidateDomain(string descricao, decimal quantidade, decimal valorUnitario)
    {
        DomainExceptionValidation.When(string.IsNullOrEmpty(descricao),
            "Descrição inválida. A descrição é obrigatória");

        DomainExceptionValidation.When(quantidade <= 0,
            "Precisa ter quantidade");

        DomainExceptionValidation.When(valorUnitario <= 0,
            "O valor é obrigatório");

        Descricao = descricao;
        Quantidade = quantidade;
        ValorUnitario = valorUnitario;
    }
}