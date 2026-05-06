using Teste.Domain.Common;
using Teste.Domain.Validation;

namespace Teste.Domain.Entity;

public sealed class Orcamento : BaseEntity
{
    public int VeiculoId { get; private set; }
    public int ClienteId { get; private set; }
    public List<Item> Itens { get; private set; } = new List<Item>();


    public Orcamento(int veiculoId, int clienteId, List<Item> itens)
    {   //Validacao de dominio, sets privados, para que sempre seja validado ao criar
        ValidateDomain(veiculoId, clienteId, itens);
    }
    
    private void ValidateDomain(int veiculoId, int clienteId, List<Item> itens)
    {
        DomainExceptionValidation.When(veiculoId <= 0,
            "Veiculo é obrigatório");
        DomainExceptionValidation.When(clienteId <= 0,
            "Clientee é obrigatório");

        DomainExceptionValidation.When(itens.Count <= 0,
            "É necessário ao menos um item para criar um orçamento");

        VeiculoId = veiculoId;
        ClienteId = clienteId;

        foreach (var item in itens)
        {
            Item it = new Item(item.Descricao, item.Quantidade, item.ValorUnitario);
            Itens.Add(it);
            
        }
    }
}